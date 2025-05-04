using BeerAndBrewery.Modules.Domain;
using BeerAndBrewery.Modules.Identity;
using BeerAndBrewery.System;
using FastEndpoints;
using FastEndpoints.Swagger;

var builder = WebApplication.CreateBuilder(args);
builder.Services
    .AddFastEndpoints()
    .SwaggerDocument();

builder.Services.AddDomainModule();
builder.Services.AddIdentityModule(builder.Configuration);

builder.Services.Configure<SqlConnectionOptions>(builder.Configuration.GetSection("ConnectionStrings"));

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.UseFastEndpoints(op =>
{
    op.Validation.EnableDataAnnotationsSupport = true;
    op.Endpoints.RoutePrefix = "api";
});
if (app.Environment.IsDevelopment())
{
    app.UseSwaggerGen();
}

await app.RunAsync();