using FluentValidation;
using OMS.WMS.Warehouse.Data.Models.Requests.Warehouses;
using OMS.WMS.Warehouse.Data.Validators.WarehouseLocations;

namespace OMS.WMS.Warehouse.Data.Validators.Warehouses;

public class CreateWarehouseRequestValidator : AbstractValidator<CreateWarehouseRequest>
{
    public CreateWarehouseRequestValidator()
    {
        RuleFor(x => x.WarehouseTypeId).GreaterThan(0);
        RuleFor(x => x.Code).NotEmpty();
        RuleFor(x => x.Description).NotEmpty();
        RuleFor(x => x.GPSLocation).NotEmpty();
        RuleFor(x => x.Notes).NotEmpty();
        RuleFor(x => x.SageEvoTypeId).GreaterThan(0);
        RuleFor(x => x.WarehouseLocationRequest).NotNull().SetValidator(new CreateWarehouseLocationRequestValidator()).When(x => x.AllowBinLocations);
    }
}