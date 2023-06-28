using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Models.Request.StockTicketRequests;
using FluentValidation;

namespace OMS.WMS.StockTicket.Api.Validators
{
    public class StockTicketDtoValidator: AbstractValidator<StockTicketDto>
    {
        public StockTicketDtoValidator() {
            RuleFor(m => m.FromWarehouseId).NotNull().NotEqual(Guid.Empty);
            RuleFor(m => m.ToWarehouseId).NotNull().NotEqual(Guid.Empty);
            RuleFor(m => m.StockTicketTypeId).Must(m => m > 0);
            RuleFor(m => m.StockTicketItems).NotNull().Must(m => m.Count > 0);
       }
    }
}
