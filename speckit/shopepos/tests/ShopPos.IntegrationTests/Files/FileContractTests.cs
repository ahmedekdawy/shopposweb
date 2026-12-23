namespace ShopPos.IntegrationTests;

public class FileContractTests(PostgresFixture f) : IClassFixture<PostgresFixture>
{
    public static async Task<HttpResponseMessage> Upload(HttpClient c, string path, string name, byte[] data)
    {
        using var form = new MultipartFormDataContent();
        form.Add(new ByteArrayContent(data), "file", name);
        form.Add(new StringContent("general"), "purpose");
        return await c.PostAsync(path, form);
    }
    public static async Task<Guid> Stored(HttpClient c, HttpResponseMessage result)
    {
        Assert.Equal(HttpStatusCode.Accepted, result.StatusCode);
        var id = (await result.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
        for (int i = 0; i < 100; i++)
        {
            var item = await c.GetFromJsonAsync<JsonElement>("uploads/" + id);
            var status = item.GetProperty("status").GetString();
            Assert.NotEqual("failed", status);
            if (status == "stored") return id;
            await Task.Delay(150);
        }
        throw new TimeoutException();
    }
    [Fact]
    public async Task FilesAndLogo()
    {
        using var api = new TestApi(f);
        await using var db = f.Open(f.A);
        await using var other = f.Open(f.B);
        using var c = await api.Signed(db);
        using var foreign = await api.Signed(other);
        var csv = "product,quantity\nMilk,1"u8.ToArray();
        var file = await Stored(c, await Upload(c, "uploads", "test.csv", csv));
        Assert.Equal(csv, await c.GetByteArrayAsync($"uploads/{file}/content"));
        Assert.Equal(HttpStatusCode.NotFound, (await foreign.GetAsync($"uploads/{file}")).StatusCode);
        Assert.Equal(HttpStatusCode.UnsupportedMediaType, (await Upload(c, "tenant/logo", "test.png", csv)).StatusCode);
        Assert.Equal(HttpStatusCode.RequestEntityTooLarge, (await Upload(c, "tenant/logo", "test.png", new byte[2097153])).StatusCode);
        var png = Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mNk+A8AAQUBAScY42YAAAAASUVORK5CYII=");
        var old = await Stored(c, await Upload(c, "tenant/logo", "test.png", png));
        foreach (var size in new[] { 64, 256 })
        {
            using var bitmap = SkiaSharp.SKBitmap.Decode(await c.GetByteArrayAsync($"uploads/{old}/content?size={size}"));
            Assert.Equal(size, bitmap.Width);
            Assert.Equal(size, bitmap.Height);
        }
        Assert.Equal(HttpStatusCode.UnsupportedMediaType, (await Upload(c, "tenant/logo", "bad.png", csv)).StatusCode);
        Assert.Contains(old.ToString(), await c.GetStringAsync("tenant/profile"));
        var next = await Stored(c, await Upload(c, "tenant/logo", "test.png", png));
        Assert.Contains(next.ToString(), await c.GetStringAsync("tenant/profile"));
        Assert.Equal(HttpStatusCode.NoContent, (await c.DeleteAsync("tenant/logo")).StatusCode);
        Assert.DoesNotContain(old.ToString(), await c.GetStringAsync("tenant/profile"));
        Assert.DoesNotContain(next.ToString(), await c.GetStringAsync("tenant/profile"));
    }
}

