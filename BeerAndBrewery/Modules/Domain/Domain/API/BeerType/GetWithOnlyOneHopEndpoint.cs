using BeerAndBrewery.Modules.Domain.API.Hop;
using BeerAndBrewery.Modules.Domain.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace BeerAndBrewery.Modules.Domain.API.BeerType;

public class GetWithOnlyOneHopEndpoint(DomainDbContext domainDbContext)
    : Endpoint<HopIdRequest, Results<Ok<List<BeerTypeResponse>>, NotFound>>
{
    public override void Configure()
    {
        Get("with_only_one_hop/{HopId}");
        Description(b => b.WithName("GetBeerTypeWithOnlyOneHop"));
        Group<BeerTypeGroup>();
    }

    public override async Task<Results<Ok<List<BeerTypeResponse>>, NotFound>> ExecuteAsync(HopIdRequest req,
        CancellationToken ct)
    {
        var hop = await domainDbContext.Hop.Where(p => p.HopId == req.HopId).FirstOrDefaultAsync(ct);
        if (hop is null)
        {
            return TypedResults.NotFound();
        }

        var beerTypesWithHop = await domainDbContext.BeerType
            .Where(bt => bt.Hops.All(h => h.HopId == req.HopId))
            .Include(bt => bt.Hops)
            .Include(bt => bt.Packages)
            .ToListAsync(ct);
        var beerTypesWithoutHop = await domainDbContext.BeerType
            .Where(bt => bt.Hops.Any(h => h.HopId != req.HopId))
            .ToListAsync(ct);
        return TypedResults.Ok(beerTypesWithHop.Except(beerTypesWithoutHop)
            .Select(BeerTypeResponse.MapAllFromBeerType).ToList());
    }
}