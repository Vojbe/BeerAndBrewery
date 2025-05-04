using BeerAndBrewery.Modules.Domain.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace BeerAndBrewery.Modules.Domain.API.Person;

public class GetAllEndpoint(DomainDbContext domainDbContext) : EndpointWithoutRequest<Ok<List<PersonResponse>>>
{
    public override void Configure()
    {
        Get("");
        Description(b => b.WithName("GetAllPeople"));
        Group<PersonGroup>();
    }

    public override async Task<Ok<List<PersonResponse>>> ExecuteAsync(CancellationToken ct)
    {
        return TypedResults.Ok(await domainDbContext.Person.Select(p => PersonResponse.MapFromPerson(p)).ToListAsync(ct));
    }
}