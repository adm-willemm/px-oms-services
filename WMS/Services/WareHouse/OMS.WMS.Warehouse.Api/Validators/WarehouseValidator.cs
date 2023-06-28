using BuildingBlocks.Domain;
using FluentValidation;

namespace OMS.WMS.Warehouse.Api.Validators
{
    public class WarehouseValidator : AbstractValidator<WarehouseDto>
    {
        public WarehouseValidator()
        {
            RuleFor(m => m).NotNull();
            RuleFor(m => m.WarehouseTypeId).GreaterThan(0);
            RuleFor(m => m.Code).NotEmpty().MaximumLength(20);
            RuleFor(m => m.Description).NotEmpty().MaximumLength(200);
            //  ...etc!
        }
    }
}
