using BeerAndBrewery.Modules.Domain.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace BeerAndBrewery.Modules.Domain.API.Package;

public class DeleteEndpoint(DomainDbContext domainDbContext) : Endpoint<PackageIdRequest, Results<NoContent, NotFound>>
{
    public override void Configure()
    {
        Delete("{PackageId}");
        Description(b => b.WithName("DeletePackage"));
        Group<PackageGroup>();
    }

    public override async Task<Results<NoContent, NotFound>> ExecuteAsync(PackageIdRequest req, CancellationToken ct)
    {
        var package = await domainDbContext.Package.Where(h => h.PackageId == req.PackageId).FirstOrDefaultAsync(ct);
        if (package is null)
        {
            return TypedResults.NotFound();
        }

        domainDbContext.Package.Remove(package);
        await domainDbContext.SaveChangesAsync(ct);
        return TypedResults.NoContent();
    }
}