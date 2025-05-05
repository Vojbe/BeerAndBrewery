using BeerAndBrewery.Modules.Domain.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace BeerAndBrewery.Modules.Domain.API.Package;

public class GetAllEndpoint(DomainDbContext domainDbContext) : EndpointWithoutRequest<Ok<List<PackageResponse>>>
{
    public override void Configure()
    {
        Get("");
        Description(b => b.WithName("GetAllPackages"));
        Group<PackageGroup>();
    }

    public override async Task<Ok<List<PackageResponse>>> ExecuteAsync(CancellationToken ct)
    {
        return TypedResults.Ok(await domainDbContext.Package.Select(p => PackageResponse.MapFromPackage(p)).ToListAsync(ct));
    }
}