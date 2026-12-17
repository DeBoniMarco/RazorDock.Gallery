using RazorDock.Blazor;
using RazorDock.Demo.Components;

var builder = WebApplication.CreateBuilder(args);
// Enable referenced Razor library assets when running locally outside Development.
builder.WebHost.UseStaticWebAssets();
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddRazorDockMultiWindow();
var app = builder.Build();
app.MapStaticAssets();
app.UseAntiforgery();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();
