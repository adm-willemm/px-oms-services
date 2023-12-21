namespace OMS.WMS.CaseManagement.Service.Infrastructure.Commands.CrmCase;


//public record CreateCaseCommand(CreateCaseInputModel model) : IRequest<OMSResponse>;
public class CreateCaseCommand : IRequest<OMSResponse>
{
    public CreateCaseInputModel CreateCaseInputModel { get; }

    public CreateCaseCommand(CreateCaseInputModel model)
    {
        CreateCaseInputModel = model;
    }
}

    
