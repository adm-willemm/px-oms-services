using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Mapster;
using OMS.WMS.Company.Service.Command.BusinessHours;
using OMS.WMS.Company.Service.Command.Retailer;

namespace OMS.WMS.Company.Service.Handler.RetailerTellers;

public class CreateCompanyBusinessHourHandler : IRequestHandler<CreateCompanyBusinessHourCommand, OMSResponse>
{
    private readonly IBusinessHourService _businessHourService;
    public CreateCompanyBusinessHourHandler(IBusinessHourService businessHourService)
    {
        _businessHourService = businessHourService;
    }

    public async Task<OMSResponse> Handle(CreateCompanyBusinessHourCommand command, CancellationToken cancellationToken)
    {
        var exist = await _businessHourService.GetCompanyBusinessHourByCompanyIdAndBusinessDayId(command.model.CompanyId, command.model.BusinessDayId);
        if (exist != null)
            return OMSResponse.CustomResponse(false, exist.Adapt<CompanyBusinessHourDto>(), "Company Business Hour already exists!");

        command.model.IsActive = true;

        var instance = await _businessHourService.CreateCompanyBusinessHour(command.model.Adapt<CompanyBusinessHour>());
        if (instance.IsNotNull())
            return OMSResponse.SuccessResponse(instance.Adapt<CompanyBusinessHourDto>());

        return OMSResponse.CustomResponse(false);
    }
}