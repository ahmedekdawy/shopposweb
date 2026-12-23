namespace ShopPos.Infrastructure;

public sealed partial class ShopPosDbContext
{
    private void ConfigureDelivery(ModelBuilder m)
    {
        Owned<UploadedFile>(m);
        Owned<SupportTicket>(m);
        Owned<SupportReply>(m);
        var file = m.Entity<UploadedFile>();
        file.HasIndex(x => new { x.Status, x.NextAttemptAt });
        file.Property(x => x.LeaseUntil).IsConcurrencyToken();
        m.Entity<SupportTicket>().HasOne<UploadedFile>().WithMany().HasForeignKey(x => new { x.TenantId, x.AttachmentId })
            .HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        m.Entity<SupportReply>().HasOne<SupportTicket>().WithMany().HasForeignKey(x => new { x.TenantId, x.TicketId })
            .HasPrincipalKey(x => new { x.TenantId, x.Id });
        var credentials = m.Entity<StorageCredential>();
        credentials.HasIndex(x => x.Provider).IsUnique();
        credentials.Property(x => x.Version).IsConcurrencyToken();
        credentials.HasQueryFilter(x => false);
    }
}
