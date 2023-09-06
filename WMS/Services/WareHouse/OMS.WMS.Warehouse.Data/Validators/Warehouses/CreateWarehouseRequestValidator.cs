using FluentValidation;
using OMS.WMS.Warehouse.Data.Requests.Warehouses;

namespace OMS.WMS.Warehouse.Data.Validators.Warehouses;

public class CreateWarehouseRequestValidator : AbstractValidator<CreateWarehouseRequest>
{
    public CreateWarehouseRequestValidator()
    {
        
    }
}