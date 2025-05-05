using BeerAndBrewery.Modules.Domain.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace BeerAndBrewery.Modules.Domain.API.Package;

public class PostEndpoint(DomainDbContext domainDbContext) : Endpoint<PostRequest, CreatedAtRoute<PackageResponse>>
{
    public override void Configure()
    {
        Post("");
        Description(b => b.WithName("CreatePackage"));
        Group<PackageGroup>();
    }

    public override async Task<CreatedAtRoute<PackageResponse>> ExecuteAsync(PostRequest req, CancellationToken ct)
    {
        var package = await domainDbContext.Package.AddAsync(new Core.Entity.Package
        {
            Material = req.Material,
            Capacity = req.Capacity
        }, ct);
        await domainDbContext.SaveChangesAsync(ct);
        var packageResponse = PackageResponse.MapFromPackage(package.Entity);
        return TypedResults.CreatedAtRoute(packageResponse, "GetPackage", new { packageResponse.PackageId });
    }
}