using BeerAndBrewery.Modules.Domain.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace BeerAndBrewery.Modules.Domain.API.Hop;

public class PutEndpoint(DomainDbContext domainDbContext) : Endpoint<PutRequest, Results<NoContent, NotFound>>
{
    public override void Configure()
    {
        Put("{hopId}");
        Description(b => b.WithName("UpdateHop"));
        Group<HopGroup>();
    }

    public override async Task<Results<NoContent, NotFound>> ExecuteAsync(PutRequest req, CancellationToken ct)
    {
        var hop = await domainDbContext.Hop.Where(h => h.HopId == req.HopId).FirstOrDefaultAsync(ct);
        if (hop is null)
        {
            return TypedResults.NotFound();
        }

        hop.Name = req.Name;
        hop.Consistency = req.Consistency;
        hop.Origin = req.Origin;
        domainDbContext.Hop.Update(hop);
        await domainDbContext.SaveChangesAsync(ct);
        return TypedResults.NoContent();
    }
}