using BeerAndBrewery.Modules.Domain.API.Package;
using BeerAndBrewery.Modules.Domain.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace BeerAndBrewery.Modules.Domain.API.BeerType;

public class GetAllCombinationsEndpoint(DomainDbContext domainDbContext)
    : EndpointWithoutRequest<Ok<List<CombinationResponse>>>
{
    public override void Configure()
    {
        Get("all_combs");
        Description(b => b.WithName("GetAllCombinations"));
        Group<BeerTypeGroup>();
    }

    public override async Task<Ok<List<CombinationResponse>>> ExecuteAsync(CancellationToken ct)
    {
        var combinations =
            from type in domainDbContext.BeerType
            from package in domainDbContext.Package
            select new
            {
                BeerType = type,
                Package = package
            };

        return TypedResults.Ok(await combinations
            .Select(c => new CombinationResponse
            {
                beerTypeResponse = BeerTypeResponse.MapFromBeerType(c.BeerType),
                packageResponse = PackageResponse.MapFromPackage(c.Package)
            }).ToListAsync(ct));
    }
}