namespace BeerAndBrewery.Modules.Domain.API.Package;

public class PackageResponse
{
    public int PackageId { get; set; }
    public string Material { get; set; } = null!;
    public int Capacity { get; set; }

    public static PackageResponse MapFromPackage(Core.Entity.Package package)
    {
        return new PackageResponse
        {
            PackageId = package.PackageId,
            Material = package.Material,
            Capacity = package.Capacity
        };
    }
}