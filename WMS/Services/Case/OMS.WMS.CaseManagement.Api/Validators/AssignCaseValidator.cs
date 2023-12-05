//using BuildingBlocks.Infrastructure.ExtensionsManager;
//using Microsoft.IdentityModel.Tokens;

//namespace OMS.WMS.CaseManagement.Api.Validators
//{
//    public class AssignCaseValidator : AbstractValidator<AssignCaseRequest>
//    {
//        public AssignCaseValidator()
//        {
//            RuleFor(x => x.CaseId)
//                .NotEmpty().WithMessage("Invalid CaseId.")
//                .Must(v => v.IsNotNull()).WithMessage("Invalid CaseId.");

//            RuleFor(x => x)
//                .Must(BeValidAssigneeCombination)
//                .WithMessage("Please provide either Team Id or User Id, not both.");

//            RuleFor(x => x.AssignToTeamId)
//                .NotEmpty().WithMessage("Team Id is required.")
//                .When(x => x.AssignToUserId.IsNullOrEmpty()); // Only required if User Id is not provided

//            RuleFor(x => x.AssignToUserId)
//                .NotEmpty().WithMessage("User Id is required.")
//                .When(x => x.AssignToTeamId.IsNullOrEmpty()); // Only required if Team Id is not provided
//        }

//        private bool BeValidAssigneeCombination(AssignCaseRequest assignCaseDto)
//        {
//            return (assignCaseDto.AssignToTeamId.IsNullOrEmpty() || assignCaseDto.AssignToUserId.IsNullOrEmpty()) &&
//                   (!assignCaseDto.AssignToTeamId.IsNullOrEmpty() || !assignCaseDto.AssignToUserId.IsNullOrEmpty());
//        }
//    }

//}
