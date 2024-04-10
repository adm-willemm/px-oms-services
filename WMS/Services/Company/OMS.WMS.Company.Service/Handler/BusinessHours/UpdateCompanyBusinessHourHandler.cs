using Mapster;
using OMS.WMS.Company.Data.Validators.Contacts;
using OMS.WMS.Company.Service.Command.Contacts;

namespace OMS.WMS.Company.Service.Handler.Addresses;

public class UpdateCompanyBusinessHourHandler : IRequestHandler<UpdateCompanyBusinessHourCommand, OMSResponse>
{
    private readonly IBusinessHourService _businessHourService;
    public UpdateCompanyBusinessHourHandler(IBusinessHourService businessHourService)
    {
        _businessHourService = businessHourService;
    }

    public async Task<OMSResponse> Handle(UpdateCompanyBusinessHourCommand command, CancellationToken cancellationToken)
    {
        var companyBusinessHour = await _businessHourService.GetCompanyBusinessHourById(command.model.Id);
        if (companyBusinessHour == null)
            return OMSResponse.CustomExistsResponse(command.model, "Could not find Company Business Hour record to update!");

        command.model.Created = companyBusinessHour.Created;
        command.model.CreatedBy = companyBusinessHour.CreatedBy;

        command.model.Modified = DateTime.Now;

        if (await _businessHourService.UpdateCompanyBusinessHour(command.model.Adapt<CompanyBusinessHour>()))
            return OMSResponse.SuccessResponse(command.model);

        return OMSResponse.CustomResponse(false);
    }
}