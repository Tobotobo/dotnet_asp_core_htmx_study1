var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

var app = builder.Build();

app.MapStaticAssets();
app.MapRazorPages();

app.MapGet("/hello", () =>
    Results.Content("<p>Hello, htmx!</p>", "text/html"));

app.Run();