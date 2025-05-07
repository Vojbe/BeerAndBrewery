using BeerAndBrewery.Modules.Domain.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace BeerAndBrewery.Modules.Domain.API.Package;

public class GetUsedInAllEndpoint(DomainDbContext domainDbContext) : EndpointWithoutRequest<Ok<List<PackageResponse>>>
{
    public override void Configure()
    {
        Get("used_in_all");
        Description(b => b.WithName("GetPackageUsedInAll"));
        Group<PackageGroup>();
    }

    public override async Task<Ok<List<PackageResponse>>> ExecuteAsync(CancellationToken ct)
    {
        var beerTypesCount = await domainDbContext.BeerType.CountAsync(ct);
        return TypedResults.Ok(await domainDbContext.Package
            .Where(p => p.BeerTypes.Count == beerTypesCount)
            .Select(p => PackageResponse.MapFromPackage(p))
            .ToListAsync(ct));
    }
}