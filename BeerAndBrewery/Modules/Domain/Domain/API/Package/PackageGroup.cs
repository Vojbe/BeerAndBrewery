using FastEndpoints;

namespace BeerAndBrewery.Modules.Domain.API.Package;

public sealed class PackageGroup : Group
{
    public PackageGroup()
    {
        Configure("package", ep =>
        {

        });
    }
}