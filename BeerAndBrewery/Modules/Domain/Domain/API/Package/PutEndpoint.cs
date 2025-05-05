using BeerAndBrewery.Modules.Domain.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace BeerAndBrewery.Modules.Domain.API.Package;

public class PutEndpoint(DomainDbContext domainDbContext) : Endpoint<PutRequest, Results<NoContent, NotFound>>
{
    public override void Configure()
    {
        Put("{packageId}");
        Description(b => b.WithName("UpdatePackage"));
        Group<PackageGroup>();
    }

    public override async Task<Results<NoContent, NotFound>> ExecuteAsync(PutRequest req, CancellationToken ct)
    {
        var package = await domainDbContext.Package.Where(h => h.PackageId == req.PackageId).FirstOrDefaultAsync(ct);
        if (package is null)
        {
            return TypedResults.NotFound();
        }

        package.Material = req.Material;
        package.Capacity = req.Capacity;
        domainDbContext.Package.Update(package);
        await domainDbContext.SaveChangesAsync(ct);
        return TypedResults.NoContent();
    }
}