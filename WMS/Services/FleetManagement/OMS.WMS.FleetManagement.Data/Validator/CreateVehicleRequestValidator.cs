using FluentValidation;

namespace OMS.WMS.FleetManagement.Data.Validators;

public class CreateVehicleRequestValidator : AbstractValidator<BuildingBlocks.Domain.Models.VehicleDto>
{
    public CreateVehicleRequestValidator()
    {           
        RuleFor(x => x.Make).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Model).NotEmpty().MaximumLength(100);
        RuleFor(x => x.RegistrationNumber).NotEmpty().MaximumLength(50);
        RuleFor(x => x.VINNumber).NotEmpty().MaximumLength(50);      
    }
}