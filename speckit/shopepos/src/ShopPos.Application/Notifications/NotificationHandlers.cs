using MediatR;
using ShopPos.Domain;

namespace ShopPos.Application;

public interface INotificationSender
{
    object Queue(Guid tenant, Guid recipient, string type, string titleAr, string titleEn, string bodyAr, string bodyEn, string link);
}
public record Channels(string Type, bool InApp, bool Push);
public record Device(string Endpoint, string P256dh, string Auth, string? DeviceInfo);
public record Notify(string Policy, string Action, Guid? Id = null, Channels? Channels = null, Device? Device = null, bool Read = true) : IRequest<object>, ICommand;
public record Inbox(bool Preferences, int Page, int PageSize) : IRequest<object>, IOperation
{
    public string Policy => "self.notifications";
}
public sealed class NotificationHandlers(RequestContext current, IStore db, TimeProvider clock) :
    INotificationSender, IRequestHandler<Notify, object>, IRequestHandler<Inbox, object>
{
    public object Queue(Guid tenant, Guid recipient, string type, string titleAr, string titleEn, string bodyAr, string bodyEn, string link)
    {
        var p = db.Query<NotificationPreference>().SingleOrDefault(x => x.TenantId == tenant && x.UserId == recipient && x.Type == type);
        var devices = p?.Push == true ? db.Query<PushSubscription>().Where(x => x.TenantId == tenant && x.UserId == recipient).ToArray() : [];
        var inbox = p?.InApp ?? true;
        var now = clock.GetUtcNow();
        if (inbox || devices.Length > 0)
        {
            var item = new Notification
            {
                TenantId = tenant,
                UserId = recipient,
                Type = type,
                TitleAr = titleAr,
                TitleEn = titleEn,
                BodyAr = bodyAr,
                BodyEn = bodyEn,
                InApp = inbox,
                CreatedAt = now,
                Link = link
            };
            db.AddRow(item);
            foreach (var device in devices) db.AddRow(new PushDelivery { TenantId = tenant, NotificationId = item.Id, SubscriptionId = device.Id, NextAttemptAt = now });
        }
        return new { inApp = inbox ? "queued" : "skipped", push = devices.Length > 0 ? "queued" : "skipped" };
    }
    public Task<object> Handle(Inbox r, CancellationToken ct)
    {
        var user = current.UserId!.Value;
        var q = new ListRequest(r.Policy, r.Page, r.PageSize);
        if (r.Preferences) return Task.FromResult<object>(q.Slice(db.Query<NotificationPreference>().Where(x => x.UserId == user)
            .OrderBy(x => x.Type).Select(x => new Channels(x.Type, x.InApp, x.Push))));
        var en = db.Query<AppUser>().Single(x => x.Id == user).Language == "en";
        return Task.FromResult<object>(q.Slice(db.Query<Notification>().Where(x => x.UserId == user && x.InApp)
            .OrderByDescending(x => x.CreatedAt).ThenBy(x => x.Id)
            .Select(x => new { x.Id, x.Type, title = en ? x.TitleEn : x.TitleAr, body = en ? x.BodyEn : x.BodyAr, x.Link, x.CreatedAt, x.IsRead })));
    }
    public Task<object> Handle(Notify r, CancellationToken ct)
    {
        var user = current.UserId!.Value;
        var tenant = current.TenantId ?? throw new ApiError(403, "shop_required");
        var now = clock.GetUtcNow();
        switch (r.Action)
        {
            case "test":
                return Task.FromResult(Queue(tenant, user, "test", "اختبار", "Test", "إشعار تجريبي", "Test notification", "/notifications"));
            case "read":
                var item = db.Query<Notification>().SingleOrDefault(x => x.Id == r.Id && x.UserId == user && x.InApp) ?? throw new ApiError(404, "missing");
                item.IsRead = r.Read;
                break;
            case "preferences":
                var input = r.Channels!;
                if (input.Type is not ("test" or "support")) throw new ApiError(400, "type");
                var p = db.Query<NotificationPreference>().SingleOrDefault(x => x.UserId == user && x.Type == input.Type);
                if (p == null) { p = new NotificationPreference { TenantId = tenant, UserId = user, Type = input.Type }; db.AddRow(p); }
                p.InApp = input.InApp; p.Push = input.Push;
                break;
            case "subscribe":
            case "remove":
                var device = db.Query<PushSubscription>().SingleOrDefault(x => x.Id == r.Id && x.UserId == user);
                if (r.Action == "remove")
                {
                    if (device != null) db.RemoveRow(device);
                    break;
                }
                var data = r.Device!;
                if (!Uri.TryCreate(data.Endpoint, UriKind.Absolute, out var url) || url.Scheme != "https" || !url.IsDefaultPort ||
                    url.UserInfo.Length != 0 || !(url.Host is "fcm.googleapis.com" or "updates.push.services.mozilla.com" or "web.push.apple.com" ||
                    url.Host.EndsWith(".notify.windows.com", StringComparison.Ordinal)) || data.Auth.Length == 0 || data.P256dh.Length == 0)
                    throw new ApiError(400, "device");
                if (device != null && (device.Auth != data.Auth || device.P256dh != data.P256dh || device.Endpoint != data.Endpoint))
                    throw new ApiError(409, "device");
                if (device == null)
                {
                    device = new PushSubscription { Id = r.Id!.Value, TenantId = tenant, UserId = user, Endpoint = data.Endpoint, Auth = data.Auth, P256dh = data.P256dh, CreatedAt = now };
                    db.AddRow(device);
                }
                device.SessionId = current.SessionId!.Value; device.LastSeenAt = now; device.DeviceInfo = data.DeviceInfo;
                break;
            default: throw new ApiError(403, "unmapped");
        }
        return Task.FromResult<object>(new { });
    }
}
