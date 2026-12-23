using Microsoft.AspNetCore.Components;
using MonogateApp.Web.Components;
using MonogateApp.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

const string ApiClientName = "Api";

builder.Services.AddHttpClient(ApiClientName);

builder.Services.AddScoped(serviceProvider =>
{
    var handler = new AuthorizationHeaderHandler(
    serviceProvider.GetRequiredService<CurrentUserService>(),
    serviceProvider.GetRequiredService<NavigationManager>())
    {
        InnerHandler = serviceProvider.GetRequiredService<IHttpMessageHandlerFactory>()
        .CreateHandler(ApiClientName)
    };

    return new HttpClient(handler, disposeHandler: false)
    {
        BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"]!)
    };
});

builder.Services.AddScoped<CurrentUserService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseUploadedFiles();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
