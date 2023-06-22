using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.Data.Validators
{
    public class WarehouseValidator: AbstractValidator<Models.WarehouseDto>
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
