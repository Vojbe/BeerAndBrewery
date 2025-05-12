using Frontend.ExternalAPI;
using Frontend.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddSingleton<TokenService>();
builder.Services.AddScoped<AuthHttpClientHandler>();
builder.Services.AddHttpClient("AuthHttpClient").AddHttpMessageHandler<AuthHttpClientHandler>();
builder.Services.AddScoped(sp =>
{
    var factory = sp.GetRequiredService<IHttpClientFactory>();
    var apiUrl = builder.Configuration.GetValue<string>("BackendApiUrl");
    var httpClient = factory.CreateClient("AuthHttpClient");
    httpClient.BaseAddress = new Uri(apiUrl!);
    return new ApiClient(apiUrl, httpClient);
});

builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddHttpClient();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

await app.RunAsync();