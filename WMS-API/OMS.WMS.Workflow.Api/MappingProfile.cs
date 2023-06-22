
using AutoMapper;

namespace OMS.WMS.Workflow.Api;

public class MappingProfile : Profile
{
	public MappingProfile()
	{
        CreateMap<Models.AccountingPeriodDto, Models.Entities.AccountingPeriod>();
        CreateMap<Models.Entities.Workflow, Models.WorkflowDto>();
        CreateMap <Models.Entities.WorkflowStatus, Models.WorkflowStatusDto>();
        CreateMap <Models.Entities.WorkflowType, Models.WorkflowTypeDto>();
        CreateMap <Models.Entities.StockTicket, Models.StockTicketDto>();
    }
}
