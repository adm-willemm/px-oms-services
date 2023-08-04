using BuildingBlocks.Infrastructure.ExtensionsManager;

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

            RuleFor(x => x)
                .Must(BeValidAssigneeCombination)
                .WithMessage("Please provide either Team Id or User Id, not both.");

                        RuleFor(x => x.CrmTeamId)
                            .NotEmpty()
                            .When(x => x.CrmUserId.IsNullOrEmpty()); // Only required if User Id is not provided

            RuleFor(x => x.CrmUserId)
                .NotEmpty()
                .When(x => x.CrmTeamId.IsNullOrEmpty()); // Only required if Team Id is not provided
        }

        private static bool BeValidAssigneeCombination(CreateCaseDetailsDto assignCaseDto)
        {
            return (assignCaseDto.CrmTeamId.IsNullOrEmpty() || assignCaseDto.CrmUserId.IsNullOrEmpty()) &&
                   (!assignCaseDto.CrmTeamId.IsNullOrEmpty() || !assignCaseDto.CrmTeamId.IsNullOrEmpty());
        }
    }
}
