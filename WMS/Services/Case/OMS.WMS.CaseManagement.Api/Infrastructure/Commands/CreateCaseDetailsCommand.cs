using OMS.WMS.CaseManagement.Api.Infrastructure.Models.Requests;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Commands;

public class CreateCaseDetailsCommand : IRequest<CaseDetailsCreationOutputModel>
{
    public CreateCaseDetailsInputModel CreateCaseInputModel { get; } 

    public CreateCaseDetailsCommand(CreateCaseDetailsInputModel model) 
    {
        CreateCaseInputModel = model; 
    }
}
