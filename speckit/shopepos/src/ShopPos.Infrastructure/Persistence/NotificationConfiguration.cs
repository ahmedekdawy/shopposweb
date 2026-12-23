namespace ShopPos.Infrastructure;

public sealed partial class ShopPosDbContext
{
    private void ConfigureNotifications(ModelBuilder m)
    {
        Owned<Notification>(m);
        Owned<NotificationPreference>(m);
        Owned<PushSubscription>(m);
        Owned<PushDelivery>(m);
        m.Entity<NotificationPreference>().HasIndex(x => new { x.TenantId, x.UserId, x.Type }).IsUnique();
        m.Entity<PushSubscription>().HasIndex(x => x.Endpoint).IsUnique();
        var job = m.Entity<PushDelivery>();
        job.HasIndex(x => new { x.Status, x.NextAttemptAt });
        job.HasOne<Notification>().WithMany().HasForeignKey(x => new { x.TenantId, x.NotificationId }).HasPrincipalKey(x => new { x.TenantId, x.Id });
        job.HasOne<PushSubscription>().WithMany().HasForeignKey(x => new { x.TenantId, x.SubscriptionId }).HasPrincipalKey(x => new { x.TenantId, x.Id });
    }
}
