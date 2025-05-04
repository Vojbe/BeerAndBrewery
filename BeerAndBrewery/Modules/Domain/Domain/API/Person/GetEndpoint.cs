using BeerAndBrewery.Modules.Domain.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace BeerAndBrewery.Modules.Domain.API.Person;

public class GetEndpoint(DomainDbContext domainDbContext) : Endpoint<PersonIdRequest, Results<Ok<PersonResponse>, NotFound>>
{
    public override void Configure()
    {
        Get("{PersonId}");
        Description(b => b.WithName("GetPerson"));
        Group<PersonGroup>();
    }

    public override async Task<Results<Ok<PersonResponse>, NotFound>> ExecuteAsync(PersonIdRequest req, CancellationToken ct)
    {
        var person = await domainDbContext.Person.Where(p => p.PersonId == req.PersonId).FirstOrDefaultAsync(ct);
        if (person is null)
        {
            return TypedResults.NotFound();
        }

        return TypedResults.Ok(PersonResponse.MapFromPerson(person));
    }
}