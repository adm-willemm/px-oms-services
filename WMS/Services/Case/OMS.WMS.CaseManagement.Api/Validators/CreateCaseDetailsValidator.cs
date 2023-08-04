namespace OMS.WMS.CaseManagement.Api.Validators
{
    public class CreateCaseDetailsValidator : AbstractValidator<CreateCaseDetailsDto>
    {
        public CreateCaseDetailsValidator()
        {
            RuleFor(x => x.ServiceTypeId).NotEmpty();
            RuleFor(x => x.RequestTypeId).NotEmpty();
            RuleFor(x => x.CaseCategoryId).NotEmpty();
            RuleFor(x => x.ServiceCaseItemId).NotEmpty();
            RuleFor(x => x.Description).NotEmpty();
        }
    }
}
