using BeerAndBrewery.Modules.Domain.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace BeerAndBrewery.Modules.Domain.API.Address;

public class DeleteEndpoint(DomainDbContext domainDbContext) : Endpoint<AddressIdRequest, Results<NoContent, NotFound>>
{
    public override void Configure()
    {
        Delete("{AddressId}");
        Description(b => b.WithName("DeleteAddress"));
        Group<AddressGroup>();
    }

    public override async Task<Results<NoContent, NotFound>> ExecuteAsync(AddressIdRequest req, CancellationToken ct)
    {
        var address = await domainDbContext.Address.Where(h => h.AddressId == req.AddressId).FirstOrDefaultAsync(ct);
        if (address is null)
        {
            return TypedResults.NotFound();
        }

        domainDbContext.Address.Remove(address);
        await domainDbContext.SaveChangesAsync(ct);
        return TypedResults.NoContent();
    }
}