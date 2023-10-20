using BuildingBlocks.Infrastructure.ExtensionsManager;
using FluentValidation;
using OMS.WMS.UserProfile.Api.Request;

namespace OMS.WMS.UserProfile.Api.Validators
{
    public class CreateDeviceUserValidator : AbstractValidator<CreateDeviceUserRequest>
    {
        public CreateDeviceUserValidator()
        {
            RuleFor(dto => dto.DeviceId).NotEmpty().WithMessage("Device Id is required.")
                .Must(v => v.IsNotEmpty()).WithMessage("Device Id cannot be empty.");
            
            RuleFor(dto => dto.PersonId).NotEmpty().WithMessage("Person Id is required.")
                .Must(v => v.IsNotEmpty()).WithMessage("Person Id cannot be empty.");
        }
    }
}
