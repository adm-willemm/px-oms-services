using OMS.WMS.CaseManagement.Api.Request;

namespace OMS.WMS.CaseManagement.Api.Validators
{
    public class CreateCaseValidator : AbstractValidator<CreateCaseRequest>
    {
        public CreateCaseValidator()
        {
            RuleFor(dto => dto.CaseTypeId).GreaterThan(0).WithMessage("CaseTypeId must be greater than 0.");
            RuleFor(dto => dto.CasePriorityId).GreaterThan(0).WithMessage("CasePriorityId must be greater than 0.");
            RuleFor(dto => dto.CaseCategoryId).GreaterThan(0).WithMessage("CaseCategoryId must be greater than 0.");
            RuleFor(dto => dto.CaseProblemReasonId).GreaterThan(0).WithMessage("CaseProblemReasonId must be greater than 0.");
            RuleFor(dto => dto.CaseProblemTypeId).GreaterThan(0).WithMessage("CaseProblemTypeId must be greater than 0.");
            RuleFor(dto => dto.CaseRequestTypeId).GreaterThan(0).WithMessage("CaseRequestTypeId must be greater than 0.");
            RuleFor(dto => dto.CaseServiceTypeId).GreaterThan(0).WithMessage("CaseServiceTypeId must be greater than 0.");
            RuleFor(dto => dto.CaseResolutionTypeId).GreaterThan(0).WithMessage("CaseResolutionTypeId must be greater than 0.");
            RuleFor(dto => dto.Description).NotEmpty().WithMessage("Case Description is required.");
            //RuleFor(dto => dto.CrmTeamId)
            //    .Cascade(CascadeMode.Stop)
            //    .Must(HaveValidGuidIfNotNull)
            //    .WithMessage("Invalid CrmTeamId.");
            //RuleFor(dto => dto.CrmUserId)
            //   .Cascade(CascadeMode.Stop)
            //    .Must(HaveValidGuidIfNotNull)
            //    .WithMessage("Invalid CrmUserId.");
            //RuleFor(dto => dto)
            //    .Must(HaveSingleValueForTeamOrUser)
            //    .WithMessage("Only one of CrmTeamId or CrmUserId can be provided.");
        }

        private static bool HaveValidGuidIfNotNull(Guid? guid)
        {
            return guid == null || Guid.TryParse(guid.ToString(), out _);
        }
        //private bool HaveValidGuidIfNotNull(Guid? guid) => guid.IsValidGuid();

        //private bool HaveSingleValueForTeamOrUser(CreateCaseRequest dto)
        //{
        //    return (dto.CrmTeamId.IsNull() && dto.CrmUserId.IsNull()) ||
        //           (dto.CrmTeamId.IsNull() || dto.CrmUserId.IsNull());
        //}
    }
}
