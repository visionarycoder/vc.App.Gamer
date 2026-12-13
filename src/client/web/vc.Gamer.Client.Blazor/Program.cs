using vc.Gamer.Client.Blazor;
using vc.Gamer.Client.Blazor.Components;
using vc.Gamer.Hosting.Composition;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddGamerWebClient();
builder.Services.AddGamer();

WebApplication app = builder.Build();

app.MapDefaultEndpoints();
app.UseStaticFiles();
app.UseAntiforgery();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

app.Run();
