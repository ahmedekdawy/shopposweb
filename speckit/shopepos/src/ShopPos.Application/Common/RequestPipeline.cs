using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;
using ShopPos.Domain;
using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace ShopPos.Application;

public interface IOperation { string Policy { get; } }
public interface ICommand : IOperation;
public interface IAudited : ICommand { Change Change { get; } }
public record Change(string Action, string Entity, Guid Id, object? Before, object? After);
public record Paged<T>(T[] Items, int Page, int PageSize, int Total);
public class ApiError(int status, string code) : Exception(code)
{
    public int Status => status;
    public string Code => Message;
}

public static class Policies
{
    public static bool Entry(string code) => code is "entry.login" or "entry.platform_login" or "entry.register"
        or "entry.store_types" or "credential.application_status" or "credential.change" or "credential.refresh" or "credential.logout";

    public static void Require(ICurrentUser user, string policy)
    {
        if (Entry(policy)) return;
        if (user.UserId == null) throw new ApiError(401, "unauthorized");
        if (policy is "self.profile" or "self.notifications" || user.Allows(policy)) return;
        throw new ApiError(403, "forbidden");
    }
}

public static class Redaction
{
    public static string? Serialize(object? value)
    {
        var node = JsonSerializer.SerializeToNode(value);
        Clean(node);
        return node?.ToJsonString();
    }

    private static void Clean(JsonNode? node)
    {
        if (node is JsonArray array)
            foreach (var child in array) Clean(child);
        if (node is not JsonObject obj) return;
        foreach (var (key, child) in obj.ToArray())
        {
            if (Regex.IsMatch(key, "password|credential|hash|token|key|challenge|secret|auth|endpoint|p256dh|cookie",
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)) obj.Remove(key);
            else Clean(child);
        }
    }
}

public sealed class RequestPipeline<T, R>(ICurrentUser user, IStore store, TimeProvider clock,
    IEnumerable<IValidator<T>> validators, ILogger<RequestPipeline<T, R>> logger) : IPipelineBehavior<T, R> where T : notnull
{
    public async Task<R> Handle(T request, RequestHandlerDelegate<R> next, CancellationToken ct)
    {
        if (request is not IOperation operation) throw new ApiError(403, "unmapped");
        Policies.Require(user, operation.Policy);
        logger.LogInformation("Dispatching {Operation}", typeof(T).Name);
        foreach (var validator in validators) await validator.ValidateAndThrowAsync(request, ct);
        if (request is not ICommand) return await next(ct);
        return await store.Transaction(async () =>
        {
            var response = await next(ct);
            if (request is IAudited audited)
            {
                var change = audited.Change;
                store.AddRow(new AuditEntry
                {
                    TenantId = user.TenantId,
                    ActorId = user.UserId ?? throw new ApiError(401, "unauthorized"),
                    Action = change.Action,
                    Entity = change.Entity,
                    EntityId = change.Id,
                    CreatedAt = clock.GetUtcNow(),
                    TraceId = Activity.Current?.TraceId.ToString() ?? Guid.NewGuid().ToString(),
                    OldValues = Redaction.Serialize(change.Before),
                    NewValues = Redaction.Serialize(change.After)
                });
            }
            return response;
        }, ct);
    }
}

