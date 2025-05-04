using BeerAndBrewery.Modules.Domain.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace BeerAndBrewery.Modules.Domain.API.Person;

public class PostEndpoint(DomainDbContext domainDbContext) : Endpoint<PostRequest, CreatedAtRoute<PersonResponse>>
{
    public override void Configure()
    {
        Post("");
        Description(b => b.WithName("CreatePerson"));
        Group<PersonGroup>();
    }

    public override async Task<CreatedAtRoute<PersonResponse>> ExecuteAsync(PostRequest req, CancellationToken ct)
    {
        var person = await domainDbContext.Person.AddAsync(new Core.Entity.Person
        {
            FirstName = req.FirstName,
            LastName = req.LastName
        }, ct);
        await domainDbContext.SaveChangesAsync(ct);
        var personResponse = PersonResponse.MapFromPerson(person.Entity);
        return TypedResults.CreatedAtRoute(personResponse, "GetPerson", new { personResponse.PersonId });
    }
}