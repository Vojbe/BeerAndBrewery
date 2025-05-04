using BeerAndBrewery.Modules.Domain.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace BeerAndBrewery.Modules.Domain.API.Person;

public class PutEndpoint(DomainDbContext domainDbContext) : Endpoint<PutRequest, Results<NoContent, NotFound>>
{
    public override void Configure()
    {
        Put("{PersonId}");
        Description(b => b.WithName("UpdatePerson"));
        Group<PersonGroup>();
    }

    public override async Task<Results<NoContent, NotFound>> ExecuteAsync(PutRequest req, CancellationToken ct)
    {
        var person = await domainDbContext.Person.Where(p => p.PersonId == req.PersonId).FirstOrDefaultAsync(ct);
        if (person is null)
        {
            return TypedResults.NotFound();
        }

        person.FirstName = req.FirstName;
        person.LastName = req.LastName;
        domainDbContext.Person.Update(person);
        await domainDbContext.SaveChangesAsync(ct);
        return TypedResults.NoContent();
    }
}