using BeerAndBrewery.Modules.Domain.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace BeerAndBrewery.Modules.Domain.API.Brewery;

public class GetLocalNotInPragueEndpoint(DomainDbContext domainDbContext)
    : EndpointWithoutRequest<Ok<List<BreweryResponse>>>
{
    public override void Configure()
    {
        Get("local_not_in_prague");
        Description(b => b.WithName("GetLocalNotInPragueEndpoint"));
        Group<BreweryGroup>();
    }

    public override async Task<Ok<List<BreweryResponse>>> ExecuteAsync(CancellationToken ct)
    {
        var breweriesNotInPrague = await domainDbContext.Brewery
            .Where(b => b.Address.City != "Praha")
            .Include(b => b.Address)
            .Include(b => b.Owner)
            .ThenInclude(o => o.Person)
            .ToListAsync(ct);
        var breweriesFromCzechRep = await domainDbContext.Brewery
            .Where(b => b.Owner.Location == "Česko")
            .Include(b => b.Address)
            .Include(b => b.Owner)
            .ThenInclude(o => o.Person)
            .ToListAsync(ct);
        return TypedResults.Ok(breweriesNotInPrague.Intersect(breweriesFromCzechRep)
            .Select(BreweryResponse.MapFromBrewery).ToList());
    }
}