using OMS.WMS.CaseManagement.Api.DTO.Request;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Validators
{
    public class CreateCaseDetailsValidator : AbstractValidator<CreateCaseDetailsDto>   
    {
        public CreateCaseDetailsValidator() 
        {
            RuleFor(x => x.ContactPersonId).NotEmpty();
            RuleFor(x => x.ServiceTypeId).NotEmpty();
            RuleFor(x => x.RequestTypeId).NotEmpty();
            RuleFor(x => x.CaseCategoryId).NotEmpty(); 
            RuleFor(x => x.StockItemId).NotEmpty();
            RuleFor(x => x.CrmTeamId).NotEmpty();
            RuleFor(x => x.CrmTeamId).NotEmpty();
            RuleFor(x => x.Description).NotEmpty();
        }
    }
}
