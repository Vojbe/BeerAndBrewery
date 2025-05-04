using BeerAndBrewery.Modules.Domain.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace BeerAndBrewery.Modules.Domain.API.Hop;

public class GetEndpoint(DomainDbContext domainDbContext) : Endpoint<HopIdRequest, Results<Ok<HopResponse>, NotFound>>
{
    public override void Configure()
    {
        Get("{HopId}");
        Description(b => b.WithName("GetHop"));
        Group<HopGroup>();
    }

    public override async Task<Results<Ok<HopResponse>, NotFound>> ExecuteAsync(HopIdRequest req, CancellationToken ct)
    {
        var hop = await domainDbContext.Hop.Where(p => p.HopId == req.HopId).FirstOrDefaultAsync(ct);
        if (hop is null)
        {
            return TypedResults.NotFound();
        }

        return TypedResults.Ok(HopResponse.MapFromHop(hop));
    }
}