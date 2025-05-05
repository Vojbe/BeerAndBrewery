using BeerAndBrewery.Modules.Domain.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace BeerAndBrewery.Modules.Domain.API.Address;

public class GetEndpoint(DomainDbContext domainDbContext) : Endpoint<AddressIdRequest, Results<Ok<AddressResponse>, NotFound>>
{
    public override void Configure()
    {
        Get("{AddressId}");
        Description(b => b.WithName("GetAddress"));
        Group<AddressGroup>();
    }

    public override async Task<Results<Ok<AddressResponse>, NotFound>> ExecuteAsync(AddressIdRequest req, CancellationToken ct)
    {
        var address = await domainDbContext.Address.Where(p => p.AddressId == req.AddressId).FirstOrDefaultAsync(ct);
        if (address is null)
        {
            return TypedResults.NotFound();
        }

        return TypedResults.Ok(AddressResponse.MapFromAddress(address));
    }
}