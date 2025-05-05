using BeerAndBrewery.Modules.Domain.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace BeerAndBrewery.Modules.Domain.API.Address;

public class GetAllEndpoint(DomainDbContext domainDbContext) : EndpointWithoutRequest<Ok<List<AddressResponse>>>
{
    public override void Configure()
    {
        Get("");
        Description(b => b.WithName("GetAllAddresses"));
        Group<AddressGroup>();
    }

    public override async Task<Ok<List<AddressResponse>>> ExecuteAsync(CancellationToken ct)
    {
        return TypedResults.Ok(await domainDbContext.Address.Select(p => AddressResponse.MapFromAddress(p)).ToListAsync(ct));
    }
}