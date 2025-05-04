using BeerAndBrewery.Modules.Domain.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace BeerAndBrewery.Modules.Domain.API.Hop;

public class GetAllEndpoint(DomainDbContext domainDbContext) : EndpointWithoutRequest<Ok<List<HopResponse>>>
{
    public override void Configure()
    {
        Get("");
        Description(b => b.WithName("GetAllHops"));
        Group<HopGroup>();
    }

    public override async Task<Ok<List<HopResponse>>> ExecuteAsync(CancellationToken ct)
    {
        return TypedResults.Ok(await domainDbContext.Hop.Select(p => HopResponse.MapFromHop(p)).ToListAsync(ct));
    }
}