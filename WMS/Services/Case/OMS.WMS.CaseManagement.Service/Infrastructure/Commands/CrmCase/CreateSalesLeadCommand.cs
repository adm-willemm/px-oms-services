namespace OMS.WMS.CaseManagement.Service.Infrastructure.Commands.CrmCase;
public class CreateSalesLeadCommand : IRequest<OMSResponse>
{
    public CreateSalesLeadInput CreateSalesLeadInput { get; }

    public CreateSalesLeadCommand(CreateSalesLeadInput model)
    {
        CreateSalesLeadInput = model;
    }
}

    
