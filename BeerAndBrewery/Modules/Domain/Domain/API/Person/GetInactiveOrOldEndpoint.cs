using BeerAndBrewery.Modules.Domain.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace BeerAndBrewery.Modules.Domain.API.Person;

public class GetInactiveOrOldEndpoint(DomainDbContext domainDbContext)
    : EndpointWithoutRequest<Ok<List<PersonResponse>>>
{
    public override void Configure()
    {
        Get("inactive_or_old");
        Description(b => b.WithName("GetInactiveOrOldPersons"));
        Group<PersonGroup>();
    }

    public override async Task<Ok<List<PersonResponse>>> ExecuteAsync(CancellationToken ct)
    {
        var inactivePersons = from e in domainDbContext.Employment
            join b in domainDbContext.Brewer on e.PersonId equals b.PersonId
            join p in domainDbContext.Person on b.PersonId equals p.PersonId
            where e.EndDate != null
            select new PersonResponse
            {
                PersonId = p.PersonId,
                FirstName = p.FirstName,
                LastName = p.LastName
            };
        var oldBrewers = from ob in domainDbContext.OldBrewers
            join p in domainDbContext.Person on ob.PersonId equals p.PersonId
            select new PersonResponse
            {
                PersonId = p.PersonId,
                FirstName = p.FirstName,
                LastName = p.LastName
            };

        return TypedResults.Ok(await inactivePersons.Union(oldBrewers).ToListAsync(ct));
    }
}