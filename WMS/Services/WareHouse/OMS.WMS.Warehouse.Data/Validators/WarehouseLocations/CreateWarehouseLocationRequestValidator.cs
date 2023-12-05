using BuildingBlocks.Domain.Models;
using FluentValidation;

namespace OMS.WMS.Warehouse.Data.Validators.WarehouseLocations;

public class CreateWarehouseLocationRequestValidator : AbstractValidator<WarehouseLocationDto>
{
    public CreateWarehouseLocationRequestValidator()
    {
        RuleFor(x => x.Code).NotEmpty();
        RuleFor(x => x.Store).NotEmpty();
        RuleFor(x => x.BinNumber).NotEmpty();
        RuleFor(x => x.Description).NotEmpty();
    }
}