namespace OMS.WMS.CaseManagement.Api.Infrastructure.Validators
{
    public class UpdateCaseCommandValidator : AbstractValidator<UpdateCaseCommand>
    {
        public UpdateCaseCommandValidator()
        {
            RuleFor(model => model).NotNull();
        }
    }
}
