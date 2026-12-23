namespace ShopPos.Infrastructure;

public sealed partial class ShopPosDbContext
{
    private void Credential<T>(ModelBuilder m) where T : CredentialRow
    {
        var b = m.Entity<T>();
        b.HasQueryFilter(x => x.TenantId == Shop && (Shop != null || (Platform && x.UserId == Principal)));
        b.Property(x => x.TenantId).IsConcurrencyToken();
        b.Property(x => x.UserId).IsConcurrencyToken();
        b.HasOne<AppUser>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
    }

    private void ConfigureSessions(ModelBuilder m)
    {
        Credential<AuthSession>(m);
        Credential<PasswordChangeChallenge>(m);
        Credential<RefreshToken>(m);
        m.Entity<PasswordChangeChallenge>().HasIndex(x => x.TokenHash).IsUnique();
        var token = m.Entity<RefreshToken>();
        token.HasIndex(x => x.TokenHash).IsUnique();
        token.HasOne<AuthSession>().WithMany().HasForeignKey(x => new { x.UserId, x.SessionId })
            .HasPrincipalKey(x => new { x.UserId, x.Id });
        token.HasOne<RefreshToken>().WithMany().HasForeignKey(x => new { x.SessionId, x.ReplacedById })
            .HasPrincipalKey(x => new { x.SessionId, x.Id }).OnDelete(DeleteBehavior.Restrict);
    }
}
