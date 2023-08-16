using BuildingBlocks.Infrastructure.ExtensionsManager;

namespace OMS.WMS.CaseManagement.Api.Validators
{
    public class UpdateCaseValidator : AbstractValidator<UpdateCaseDto>
    {
        public UpdateCaseValidator()
        {
            RuleFor(x => x.CaseId)
                .Must(HaveValidGuidIfNotNull)
                .WithMessage("Invalid Case Id");

            RuleFor(dto => dto.CaseTypeId).GreaterThan(0).WithMessage("CaseTypeId must be greater than 0.");
            RuleFor(dto => dto.CasePriorityId).GreaterThan(0).WithMessage("CasePriorityId must be greater than 0.");
            RuleFor(dto => dto.CaseAreaId).GreaterThan(0).WithMessage("CaseAreaId must be greater than 0.");
            RuleFor(dto => dto.CaseSourceId).GreaterThan(0).WithMessage("CaseSourceId must be greater than 0.");
            RuleFor(dto => dto.CaseProblemTypeId).GreaterThan(0).WithMessage("CaseProblemTypeId must be greater than 0.");
            RuleFor(dto => dto.CaseSolutionTypeId).GreaterThan(0).WithMessage("CaseSolutionTypeId must be greater than 0.");
            RuleFor(dto => dto.CompanyId).NotEmpty().NotEqual(Guid.Empty);
            RuleFor(dto => dto.CompanyContactPersonId).NotEmpty().NotEqual(Guid.Empty);
            RuleFor(dto => dto.CompanyAddressId).NotEmpty().NotEqual(Guid.Empty);
            RuleFor(dto => dto.CrmTeamId)
                .Cascade(CascadeMode.Stop)
                .Must(HaveValidGuidIfNotNull)
                .WithMessage("Invalid CrmTeamId.");
            RuleFor(dto => dto.CrmUserId)
               .Cascade(CascadeMode.Stop)
                .Must(HaveValidGuidIfNotNull)
                .WithMessage("Invalid CrmUserId.");
            RuleFor(dto => dto)
                .Must(HaveSingleValueForTeamOrUser)
                .WithMessage("Only one of CrmTeamId or CrmUserId can be provided.");
        }

        private static bool HaveValidGuidIfNotNull(Guid? guid)
        {
            return guid == null || Guid.TryParse(guid.ToString(), out _);
        }
        //private static bool HaveValidGuidIfNotNull(Guid? guid) => guid.IsValidGuid();

        private static bool HaveSingleValueForTeamOrUser(UpdateCaseDto dto)
        { 
            return (dto.CrmTeamId.IsNull() && dto.CrmUserId.IsNull()) ||
                   (dto.CrmTeamId.IsNull() || dto.CrmUserId.IsNull());
        }
    }
}
