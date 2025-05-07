using BeerAndBrewery.Modules.Domain.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace BeerAndBrewery.Modules.Domain.API.BeerType;

public class GetFullOuterJoinEndpoint(DomainDbContext domainDbContext)
    : EndpointWithoutRequest<Ok<List<FullOuterJoinResponse>>>
{
    public override void Configure()
    {
        Get("full_outer_join");
        Description(b => b.WithName("GetFullOuterJoin"));
        Group<BeerTypeGroup>();
    }

    public override async Task<Ok<List<FullOuterJoinResponse>>> ExecuteAsync(CancellationToken ct)
    {
        var leftJoin = from bt in domainDbContext.BeerType
            from h in bt.Hops.DefaultIfEmpty()
            select new FullOuterJoinResponse
            {
                BeerTypeId = bt.BeerTypeId,
                BeerTypeName = bt.Name,
                Degree = bt.Degree,
                HopId = h != null ? h.HopId : null,
                HopName = h != null ? h.Name : null,
                Consistency = h != null ? h.Consistency : null,
                Origin = h != null ? h.Origin : null,
            };

        var rightJoin = from h in domainDbContext.Hop
            from bt in h.BeerTypes.DefaultIfEmpty()
            select new FullOuterJoinResponse
            {
                BeerTypeId = bt != null ? bt.BeerTypeId : null,
                BeerTypeName = bt != null ? bt.Name : null,
                Degree = bt != null ? bt.Degree : null,
                HopId = h.HopId,
                HopName = h.Name,
                Consistency = h.Consistency,
                Origin = h.Origin,
            };

        return TypedResults.Ok(await leftJoin.Union(rightJoin).ToListAsync(ct));
    }
}