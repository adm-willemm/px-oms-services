using OMS.WMS.Inventory.Api.Request;

namespace OMS.WMS.Inventory.Api.Validators
{
    public class CreateInventoryValidator : AbstractValidator<CreateInventoryRequest>
    {
        public CreateInventoryValidator()
        {
            RuleFor(req => req.InvoiceAmount).GreaterThan(0).WithMessage("InvoiceAmount must be greater than 0.");
            RuleFor(req => req.UOMId).GreaterThan(0).WithMessage("UOMId must be greater than 0.");
            RuleFor(req => req.ProductId).NotEmpty().NotEqual(Guid.Empty).WithMessage("ProductId is required");
            RuleFor(req => req.WarehouseId).NotEmpty().NotEqual(Guid.Empty).WithMessage("WarehouseId is required");
            RuleFor(req => req.WarehouseLocationId).NotEmpty().NotEqual(Guid.Empty).WithMessage("WarehouseLocationId is required");
            RuleFor(req => req.UnitPrice).GreaterThan(0).WithMessage("UnitPrice must be greater than 0.");
            RuleFor(req => req.SerialNumber).NotEmpty().WithMessage("SerialNumber is required.");
            RuleFor(req => req.InvoiceNumber).NotEmpty().WithMessage("InvoiceNumber is required.");
        } 
    }
}
