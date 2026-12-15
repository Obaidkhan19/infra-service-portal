var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

builder.Services.AddHttpClient("ServiceApi", client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["Api:BaseUrl"] ?? "http://localhost:5000"
    );
});

var app = builder.Build();

app.UseRouting();
app.UseStaticFiles();

app.MapRazorPages();

app.Run();