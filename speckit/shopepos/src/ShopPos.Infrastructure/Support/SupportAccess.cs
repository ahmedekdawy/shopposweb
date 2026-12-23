namespace ShopPos.Infrastructure;

public class SupportAccess(ShopPosDbContext db, RequestContext current) : ISupportAccess
{
    public async Task Bind(Guid id, bool write, CancellationToken ct)
    {
        if (!current.IsPlatform || !current.Allows("support.manage")) throw new ApiError(403, "forbidden");
        var query = write ? db.Set<SupportTicket>().FromSql($"select * from support_ticket where id={id} for update") : db.Set<SupportTicket>().AsQueryable();
        var tenant = await query.IgnoreQueryFilters().Where(x => x.Id == id).Select(x => (Guid?)x.TenantId).SingleOrDefaultAsync(ct);
        current.BindShop(tenant ?? throw new ApiError(404, "missing"));
    }
    public object List(ListRequest request)
    {
        if (!current.IsPlatform || !current.Allows("support.manage")) throw new ApiError(403, "forbidden");
        return request.Slice(db.Set<SupportTicket>().IgnoreQueryFilters().OrderByDescending(x => x.CreatedAt).ThenBy(x => x.Id)
            .Select(x => new { x.Id, x.TenantId, x.Subject, x.Status, x.CreatedAt }));
    }
    public object Contacts(bool en)
    {
        var settings = db.Set<PlatformSetting>().IgnoreQueryFilters().Where(x => x.Key == "support.phone" || x.Key == "support.email" || x.Key == "support.whatsapp")
            .ToDictionary(x => x.Key, x => x.Value);
        return new
        {
            help = en ? "Use the home menu to open a page. Contact your administrator to request access or reset a password." :
            "اختر الصفحة من القائمة الرئيسية. تواصل مع مدير المحل لطلب صلاحية أو إعادة تعيين كلمة المرور.",
            phone = settings.GetValueOrDefault("support.phone"),
            email = settings.GetValueOrDefault("support.email"),
            whatsapp = settings.GetValueOrDefault("support.whatsapp")
        };
    }
}
