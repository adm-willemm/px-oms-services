namespace OMS.WMS.CaseManagement.Api.Validators
{
    public class UpdateJobCardValidator : AbstractValidator<UpdateJobCardRequest>
    {
        public UpdateJobCardValidator()
        {
            RuleFor(x => x.JobCardId)
                .NotEmpty()
                .WithMessage("Invalid JobCard Id");

            RuleFor(x => x.JobCardOperatingTime)
                .NotNull()
                .WithMessage("JobCardOperatingTime is required");

            RuleFor(x => (int)x.CurrentStatusId)
                .GreaterThan(0).WithMessage("CurrentStatusId must be greater than 0.");
        }
    }
}
