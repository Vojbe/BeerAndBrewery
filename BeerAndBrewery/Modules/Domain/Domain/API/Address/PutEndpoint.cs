using BeerAndBrewery.Modules.Domain.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace BeerAndBrewery.Modules.Domain.API.Address;

public class PutEndpoint(DomainDbContext domainDbContext) : Endpoint<PutRequest, Results<NoContent, NotFound>>
{
    public override void Configure()
    {
        Put("{addressId}");
        Description(b => b.WithName("UpdateAddress"));
        Group<AddressGroup>();
    }

    public override async Task<Results<NoContent, NotFound>> ExecuteAsync(PutRequest req, CancellationToken ct)
    {
        var address = await domainDbContext.Address.Where(h => h.AddressId == req.AddressId).FirstOrDefaultAsync(ct);
        if (address is null)
        {
            return TypedResults.NotFound();
        }

        address.Street = req.Street;
        address.City = req.City;
        address.Number = req.Number;
        address.PostalCode = req.PostalCode;
        domainDbContext.Address.Update(address);
        await domainDbContext.SaveChangesAsync(ct);
        return TypedResults.NoContent();
    }
}