using FreeStyler.Components;
using FreeStyler.Services;

var builder = WebApplication.CreateBuilder(args);

// ✅ Configure typed HttpClient for StyleService
builder.Services.AddHttpClient<StyleService>(client =>
{
    client.BaseAddress = new Uri("http://localhost:5020/"); // Use HTTPS if your dev server runs on HTTPS
});

// Add services to the container
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();
app.Use(async (context, next) =>
{
    context.Response.Headers["X-Frame-Options"] = "ALLOWALL";
    context.Response.Headers["Content-Security-Policy"] =
        "frame-ancestors 'self' http://localhost:5015 http://127.0.0.1:5015";
    await next();
});

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
