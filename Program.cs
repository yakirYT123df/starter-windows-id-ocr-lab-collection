// Lab Sample Collection Identity Check (ASP.NET Core minimal API, style B). Port 8082 on the FaceOnLive service.
using LabCollection;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpClient<DocumentClient>(client =>
    client.BaseAddress = new Uri(builder.Configuration["SdkService:BaseUrl"] ?? "http://127.0.0.1:8082"));

var app = builder.Build();

var frontend = new PhysicalFileProvider(Path.Combine(app.Environment.ContentRootPath, "frontend"));
app.UseDefaultFiles(new DefaultFilesOptions { FileProvider = frontend });
app.UseStaticFiles(new StaticFileOptions { FileProvider = frontend });

app.MapPost("/api/verify", async (IFormFile image, DocumentClient client) =>
{
    if (image.Length == 0)
        return Results.BadRequest(new { error = "image is required" });

    using var buffer = new MemoryStream();
    await image.CopyToAsync(buffer);

    try
    {
        return Results.Ok(await client.CheckAsync(buffer.ToArray()));
    }
    catch (NotImplementedException ex)
    {
        return Results.Problem(ex.Message, statusCode: 501);
    }
    catch (HttpRequestException ex)
    {
        return Results.Problem("SDK service unreachable: " + ex.Message, statusCode: 503);
    }
});

app.Run();
