
namespace OMS.WMS.Company.Service.Handler.Company;

public class CreateCompanyPersonHandler : IRequestHandler<Command.Company.CreateCompanyPersonCommand, OMSResponse>
{
    private readonly ICompanyService _companyService;
    public CreateCompanyPersonHandler(ICompanyService companyService)
    {
        _companyService = companyService;
    }
    public async Task<OMSResponse> Handle(Command.Company.CreateCompanyPersonCommand command, CancellationToken cancellationToken)
    {
        var result = await _companyService.CreateCompanyPerson(command.companyId, command.personId);
        return OMSResponse.CustomResponse(result);
    }
}