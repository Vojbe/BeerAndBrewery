using BeerAndBrewery.Modules.Domain.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace BeerAndBrewery.Modules.Domain.API.Hop;

public class PostEndpoint(DomainDbContext domainDbContext) : Endpoint<PostRequest, CreatedAtRoute<HopResponse>>
{
    public override void Configure()
    {
        Post("");
        Description(b => b.WithName("CreateHop"));
        Group<HopGroup>();
    }

    public override async Task<CreatedAtRoute<HopResponse>> ExecuteAsync(PostRequest req, CancellationToken ct)
    {
        var hop = await domainDbContext.Hop.AddAsync(new Core.Entity.Hop
        {
            Name = req.Name,
            Consistency = req.Consistency,
            Origin = req.Origin
        }, ct);
        await domainDbContext.SaveChangesAsync(ct);
        var hopResponse = HopResponse.MapFromHop(hop.Entity);
        return TypedResults.CreatedAtRoute(hopResponse, "GetHop", new { hopResponse.HopId });
    }
}