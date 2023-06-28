using BuildingBlocks.Domain.Models.Request.StockTicketRequests;
using FluentValidation;

namespace OMS.WMS.StockTicket.Api.Validators
{
    public class WorkflowValidator : AbstractValidator<WorkflowDto>
    {
        public WorkflowValidator()
        {
            RuleFor(m => m).NotNull();
            //RuleFor(m => m.).GreaterThan(0);
            //RuleFor(m => m.Code).NotEmpty().MaximumLength(20);
            //RuleFor(m => m.Description).NotEmpty().MaximumLength(200);
            //  ...etc!
        }
    }
}
