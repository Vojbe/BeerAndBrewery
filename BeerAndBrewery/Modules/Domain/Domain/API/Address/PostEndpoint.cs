using BeerAndBrewery.Modules.Domain.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace BeerAndBrewery.Modules.Domain.API.Address;

public class PostEndpoint(DomainDbContext domainDbContext) : Endpoint<PostRequest, CreatedAtRoute<AddressResponse>>
{
    public override void Configure()
    {
        Post("");
        Description(b => b.WithName("CreateAddress"));
        Group<AddressGroup>();
    }

    public override async Task<CreatedAtRoute<AddressResponse>> ExecuteAsync(PostRequest req, CancellationToken ct)
    {
        var address = await domainDbContext.Address.AddAsync(new Core.Entity.Address
        {
            Street = req.Street,
            City = req.City,
            Number = req.Number,
            PostalCode = req.PostalCode
        }, ct);
        await domainDbContext.SaveChangesAsync(ct);
        var addressResponse = AddressResponse.MapFromAddress(address.Entity);
        return TypedResults.CreatedAtRoute(addressResponse, "GetAddress", new { addressResponse.AddressId });
    }
}