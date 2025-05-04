using BeerAndBrewery.Modules.Domain.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace BeerAndBrewery.Modules.Domain.API.Person;

public class DeleteEndpoint(DomainDbContext domainDbContext) : Endpoint<PersonIdRequest, Results<NoContent, NotFound>>
{
    public override void Configure()
    {
        Delete("{PersonId}");
        Description(b => b.WithName("DeletePerson"));
        Group<PersonGroup>();
    }

    public override async Task<Results<NoContent, NotFound>> ExecuteAsync(PersonIdRequest req, CancellationToken ct)
    {
        var person = await domainDbContext.Person.Where(p => p.PersonId == req.PersonId).FirstOrDefaultAsync(ct);
        if (person is null)
        {
            return TypedResults.NotFound();
        }

        domainDbContext.Person.Remove(person);
        await domainDbContext.SaveChangesAsync(ct);
        return TypedResults.NoContent();
    }
}