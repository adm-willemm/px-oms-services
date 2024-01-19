using Mapster;
using OMS.WMS.Company.Data.Validators.Company;
using OMS.WMS.Company.Service.Command.Company;

namespace OMS.WMS.Company.Service.Handler.Companies;

public class SaveCompanyDeltaSync : IRequestHandler<SaveCompanyDeltaCommand, OMSResponse>
{
    private readonly ICompanyDeltaService _companyDeltaService;

    public SaveCompanyDeltaSync(ICompanyDeltaService companyDeltaService)
    {
        _companyDeltaService = companyDeltaService;
    }

    public async Task<OMSResponse> Handle(SaveCompanyDeltaCommand command, CancellationToken cancellationToken)
    {        
        await _companyDeltaService.SaveDelta(command.model.Adapt<CompanyDeltaSynch>());
        return OMSResponse.CustomResponse(false);
    }
}