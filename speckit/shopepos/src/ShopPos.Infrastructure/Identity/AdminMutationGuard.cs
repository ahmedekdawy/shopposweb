namespace ShopPos.Infrastructure;

public sealed class AdminMutationGuard(ShopPosDbContext db, RequestContext current) : IAdminMutationGuard
{
    public async Task Lock(string permission, CancellationToken ct)
    {
        var id = current.TenantId ?? throw new ApiError(403, "forbidden");
        await db.Database.ExecuteSqlAsync($"select id from tenant where id={id} for update", ct);
        if (!await (from u in db.Set<AppUser>()
                    join ur in db.Set<UserRole>() on u.Id equals ur.UserId
                    join rp in db.Set<RolePermission>() on ur.RoleId equals rp.RoleId
                    join p in db.Set<Permission>() on rp.PermissionId equals p.Id
                    where u.Id == current.UserId && u.IsActive && p.Code == permission
                    select u.Id).AnyAsync(ct)) throw new ApiError(403, "forbidden");
    }
    public async Task Check(CancellationToken ct)
    {
        await db.SaveChangesAsync(ct);
        var count = await (from u in db.Set<AppUser>()
                           join ur in db.Set<UserRole>() on u.Id equals ur.UserId
                           join role in db.Set<Role>() on ur.RoleId equals role.Id
                           where u.IsActive && role.SystemKey == "Admin" && role.IsSystem
                           select u.Id).Distinct().CountAsync(ct);
        if (count == 0) throw new ApiError(409, "last_admin");
    }
    public async Task<AppUser> Account(Guid id, CancellationToken ct) =>
        await db.Set<AppUser>().FromSql($"select * from app_user where id={id} and tenant_id={current.TenantId} for update")
            .SingleOrDefaultAsync(ct) ?? throw new ApiError(404, "missing");
}

