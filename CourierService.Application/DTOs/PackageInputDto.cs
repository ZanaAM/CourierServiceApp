
namespace CourierService.Application.DTOs
{
    public record PackageInputDto(
    string Id,
    decimal Weight,
    decimal Distance,
    string? OfferCode = null);

    public record DeliveryInputDto(
        decimal BaseDeliveryCost,
        int NumberOfPackages,
        List<PackageInputDto> Packages,
        int NumberOfVehicles = 0,
        decimal MaxSpeed = 0,
        decimal MaxWeight = 0);

    public record PackageResultDto(
        string Id,
        decimal Discount,
        decimal TotalCost,
        double DeliveryTime = 0);

    public record DeliveryResultDto(
        List<PackageResultDto> Packages);
}
