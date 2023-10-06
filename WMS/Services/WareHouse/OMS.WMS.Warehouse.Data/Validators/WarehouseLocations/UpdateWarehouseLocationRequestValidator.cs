using FluentValidation;
using OMS.WMS.Warehouse.Data.Models.Requests.WarehouseLocations;

namespace OMS.WMS.Warehouse.Data.Validators.WarehouseLocations;

public class UpdateWarehouseLocationRequestValidator : AbstractValidator<UpdateWarehouseLocationRequest>
{
    public UpdateWarehouseLocationRequestValidator()
    {
        RuleFor(x => x.Code).NotEmpty();
        RuleFor(x => x.Store).NotEmpty();
        RuleFor(x => x.BinNumber).NotEmpty();
        RuleFor(x => x.Description).NotEmpty();
    }
}