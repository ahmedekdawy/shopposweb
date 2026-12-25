global using Microsoft.EntityFrameworkCore;
global using ShopPos.Application;
global using ShopPos.Domain;

namespace ShopPos.Infrastructure;

public sealed partial class ShopPosDbContext(DbContextOptions<ShopPosDbContext> options, RequestContext context,
    TimeProvider clock) : DbContext(options), IStore
{
    public static DbContextOptions<ShopPosDbContext> Options(string? connection) =>
        new DbContextOptionsBuilder<ShopPosDbContext>().UseNpgsql(connection,
            x => x.MigrationsHistoryTable("ef_migrations_history")).UseSnakeCaseNamingConvention().Options;

    public Guid? Shop => context.TenantId;
    public Guid? Principal => context.UserId;
    public bool Platform => context.IsPlatform;
    public IQueryable<T> Query<T>() where T : class => Set<T>();
    public void AddRow<T>(T row) where T : class => Add(row);
    public void RemoveRow<T>(T row) where T : class => Remove(row);

    public async Task<T> Transaction<T>(Func<Task<T>> action, CancellationToken ct)
    {
        await using var tx = await Database.BeginTransactionAsync(ct);
        var result = await action();
        await SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return result;
    }

    private void Owned<T>(ModelBuilder model) where T : Row, IShopRow
    {
        var b = model.Entity<T>();
        b.HasQueryFilter(x => x.TenantId == Shop);
        b.Property(x => x.TenantId).IsConcurrencyToken();
        b.HasAlternateKey(x => new { x.TenantId, x.Id });
        b.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
    }

    protected override void OnModelCreating(ModelBuilder m)
    {
        ConfigureSessions(m);
        ConfigureDelivery(m);
        ConfigureNotifications(m);
        Owned<Branch>(m);
        Owned<Setting>(m);
        Owned<Role>(m);
        Owned<UserRole>(m);
        Owned<RolePermission>(m);
        Owned<Page>(m);
        const string hasName = "coalesce(name_ar, '') ~ '[^[:space:]]' or coalesce(name_en, '') ~ '[^[:space:]]'";
        var t = m.Entity<Tenant>();
        t.ToTable(b => b.HasCheckConstraint("ck_tenant_name", hasName));
        t.HasQueryFilter(x => x.Id == Shop);
        t.HasIndex(x => x.Slug).IsUnique();
        t.HasOne<StoreType>().WithMany().HasForeignKey(x => x.StoreTypeId).OnDelete(DeleteBehavior.Restrict);
        t.ToTable(b => b.HasCheckConstraint("ck_tenant_status", "status in ('active','pending','rejected')"));
        var type = m.Entity<StoreType>();
        type.ToTable(b => b.HasCheckConstraint("ck_store_type_name", hasName));
        type.HasQueryFilter(x => x.Status == "approved" || Platform || (Shop != null && x.ProposedByTenantId == Shop));
        type.HasOne<Tenant>().WithMany().HasForeignKey(x => x.ProposedByTenantId).OnDelete(DeleteBehavior.Restrict);
        type.ToTable(b => b.HasCheckConstraint("ck_store_type_status", "status in ('approved','pending','rejected')"));
        m.Entity<Setting>().HasIndex(x => new { x.TenantId, x.Key }).IsUnique();
        m.Entity<Setting>().Property(x => x.Value).HasColumnType("jsonb");
        m.Entity<PlatformSetting>().HasIndex(x => x.Key).IsUnique();
        m.Entity<PlatformSetting>().HasQueryFilter(x => Platform);

        var u = m.Entity<AppUser>();
        u.HasQueryFilter(x => (Shop != null || Platform) && x.TenantId == Shop);
        u.HasIndex(x => x.UserName).IsUnique();
        u.HasIndex(x => x.Email).IsUnique();
        u.HasIndex(x => new { x.TenantId, x.Id }).IsUnique();
        u.Property(x => x.TenantId).IsConcurrencyToken();
        u.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
        u.ToTable(b => b.HasCheckConstraint("ck_user_language", "language in ('ar','en')"));
        m.Entity<Role>().HasIndex(x => new { x.TenantId, x.SystemKey }).IsUnique();
        var ur = m.Entity<UserRole>();
        ur.HasIndex(x => new { x.TenantId, x.UserId, x.RoleId }).IsUnique();
        ur.HasOne<Role>().WithMany().HasForeignKey(x => new { x.TenantId, x.RoleId })
            .HasPrincipalKey(x => new { x.TenantId, x.Id });
        var p = m.Entity<Permission>();
        p.HasIndex(x => x.Code).IsUnique();
        p.HasAlternateKey(x => new { x.Audience, x.Id });
        p.HasQueryFilter(x => Platform || x.Audience == "shop");
        var rp = m.Entity<RolePermission>();
        rp.HasIndex(x => new { x.TenantId, x.RoleId, x.PermissionId }).IsUnique();
        rp.HasOne<Role>().WithMany().HasForeignKey(x => new { x.TenantId, x.RoleId })
            .HasPrincipalKey(x => new { x.TenantId, x.Id });
        rp.HasOne<Permission>().WithMany().HasForeignKey(x => new { x.Audience, x.PermissionId })
            .HasPrincipalKey(x => new { x.Audience, x.Id });
        rp.ToTable(b => b.HasCheckConstraint("ck_shop_grant",
            "audience = 'shop' and scope in ('own','all') and (limit_value is null or limit_value between 0 and 100)"));
        var pg = m.Entity<PlatformGrant>();
        pg.HasQueryFilter(x => Platform);
        pg.HasIndex(x => new { x.UserId, x.PermissionId }).IsUnique();
        pg.HasOne<Permission>().WithMany().HasForeignKey(x => new { x.Audience, x.PermissionId })
            .HasPrincipalKey(x => new { x.Audience, x.Id });
        pg.HasOne<AppUser>().WithMany().HasForeignKey(x => x.UserId);
        pg.ToTable(b => b.HasCheckConstraint("ck_platform_grant", "audience = 'platform'"));
        var page = m.Entity<Page>();
        page.HasIndex(x => new { x.TenantId, x.Route }).IsUnique();
        page.HasOne<Page>().WithMany().HasForeignKey(x => new { x.TenantId, x.ParentId })
            .HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        page.HasOne<Permission>().WithMany().HasForeignKey(x => x.RequiredPermissionId);
        var log = m.Entity<AuditEntry>();
        log.ToTable("audit_log");
        log.HasQueryFilter(x => (Platform || Shop != null) && x.TenantId == Shop);
        log.HasOne<AppUser>().WithMany().HasForeignKey(x => x.ActorId).OnDelete(DeleteBehavior.Restrict);
        log.Property(x => x.OldValues).HasColumnType("jsonb");
        log.Property(x => x.NewValues).HasColumnType("jsonb");
    }

    private void Guard()
    {
        foreach (var e in ChangeTracker.Entries().Where(e => e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted))
        {
            bool allowed = e.Entity switch
            {
                CredentialRow credential => credential.TenantId == Shop && (Shop.HasValue || credential.UserId == Principal),
                IShopRow row => row.TenantId == Shop,
                Tenant tenant => tenant.Id == Shop,
                AppUser user => (Platform || Shop.HasValue) && user.TenantId == Shop,
                AuditEntry audit => (Platform || Shop.HasValue) && audit.TenantId == Shop && e.State == EntityState.Added,
                StoreType s when e.State == EntityState.Added && Shop.HasValue => s.ProposedByTenantId == Shop && s.Status == "pending",
                Permission or PlatformGrant or PlatformSetting or StoreType => Platform,
                _ => false
            };
            if (!allowed) throw new UnauthorizedAccessException();
            if (e.Entity is LocalizedName { NameAr: null, NameEn: null })
                throw new ArgumentException("name");
            if (e.Entity is Named n && (string.IsNullOrWhiteSpace(n.NameAr) || string.IsNullOrWhiteSpace(n.NameEn)))
                throw new ArgumentException("name");
            if (e.Entity is AppUser account)
            {
                account.UpdatedAt = clock.GetUtcNow();
                if (e.State == EntityState.Added) account.CreatedAt = account.UpdatedAt;
                else e.Property(nameof(AppUser.CreatedAt)).IsModified = false;
            }
        }
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        Guard();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        Guard();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }
}
