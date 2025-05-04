using BeerAndBrewery.Modules.Domain.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace BeerAndBrewery.Modules.Domain.API.Hop;

public class DeleteEndpoint(DomainDbContext domainDbContext) : Endpoint<HopIdRequest, Results<NoContent, NotFound>>
{
    public override void Configure()
    {
        Delete("{HopId}");
        Description(b => b.WithName("DeleteHop"));
        Group<HopGroup>();
    }

    public override async Task<Results<NoContent, NotFound>> ExecuteAsync(HopIdRequest req, CancellationToken ct)
    {
        var hop = await domainDbContext.Hop.Where(p => p.HopId == req.HopId).FirstOrDefaultAsync(ct);
        if (hop is null)
        {
            return TypedResults.NotFound();
        }

        domainDbContext.Hop.Remove(hop);
        await domainDbContext.SaveChangesAsync(ct);
        return TypedResults.NoContent();
    }
}