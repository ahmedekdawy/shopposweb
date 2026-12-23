namespace ShopPos.Application;

public interface ICurrentUser
{
    Guid? TenantId { get; }
    Guid? UserId { get; }
    bool IsPlatform { get; }
    bool Allows(string code);
}

public sealed class RequestContext(Guid? tenantId = null, Guid? userId = null) : ICurrentUser
{
    public Guid? TenantId { get; private set; } = tenantId;
    public Guid? UserId { get; private set; } = userId;
    public bool IsPlatform => TenantId == null && UserId.HasValue;
    public Guid? SessionId { get; set; }
    public Grant[] Grants { get; set; } = [];
    private HashSet<string> permissions = [];
    public bool Allows(string code) => UserId.HasValue && permissions.Contains(code);
    public void BindShop(Guid id)
    {
        if (TenantId != null) throw new UnauthorizedAccessException();
        TenantId = id;
        UserId = null;
        permissions.Clear();
    }
    public void Authenticate(Guid? tenant, Guid user, IEnumerable<string> codes)
    {
        if (UserId.HasValue) throw new InvalidOperationException();
        (TenantId, UserId, permissions) = (tenant, user, codes.ToHashSet());
    }
}

public interface IStore
{
    IQueryable<T> Query<T>() where T : class;
    void AddRow<T>(T row) where T : class;
    void RemoveRow<T>(T row) where T : class;
    Task<int> SaveChangesAsync(CancellationToken ct = default);
    Task<T> Transaction<T>(Func<Task<T>> action, CancellationToken ct);
}



