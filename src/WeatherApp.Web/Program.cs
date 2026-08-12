using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using NodaTime;
using WeatherApp.Application.Options;
using WeatherApp.Web.Components;
using WeatherApp.Web.Configuration;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddOptions<WeatherApiOptions>()
    .BindConfiguration(WeatherApiOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services
    .AddOptions<AppMemoryCacheOptions>()
    .BindConfiguration(AppMemoryCacheOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddSingleton<IClock>(SystemClock.Instance);

builder.Services.AddMemoryCache();
builder.Services.AddSingleton<IConfigureOptions<MemoryCacheOptions>, MemoryCacheConfigureOptions>();

builder.Services.AddMediatR(cfg => 
    cfg.RegisterServicesFromAssemblyContaining<WeatherApp.Application.AssemblyReference>());

builder.Services.AddWeatherApiClient();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
