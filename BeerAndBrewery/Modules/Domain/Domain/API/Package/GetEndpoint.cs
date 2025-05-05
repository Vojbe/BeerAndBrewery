using BeerAndBrewery.Modules.Domain.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace BeerAndBrewery.Modules.Domain.API.Package;

public class GetEndpoint(DomainDbContext domainDbContext) : Endpoint<PackageIdRequest, Results<Ok<PackageResponse>, NotFound>>
{
    public override void Configure()
    {
        Get("{PackageId}");
        Description(b => b.WithName("GetPackage"));
        Group<PackageGroup>();
    }

    public override async Task<Results<Ok<PackageResponse>, NotFound>> ExecuteAsync(PackageIdRequest req, CancellationToken ct)
    {
        var package = await domainDbContext.Package.Where(p => p.PackageId == req.PackageId).FirstOrDefaultAsync(ct);
        if (package is null)
        {
            return TypedResults.NotFound();
        }

        return TypedResults.Ok(PackageResponse.MapFromPackage(package));
    }
}