
using AutoMapper;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Entities;
using OMS.WMS.Services.Workflow.Entities;

namespace OMS.WMS.Workflow.Api;

public class MappingProfile : Profile
{
	public MappingProfile()
	{
        CreateMap<AccountingPeriodDto, AccountingPeriod>();
        CreateMap<Services.Workflow.Entities.Workflow, WorkflowDto>();
        CreateMap <WorkflowStatus, WorkflowStatusDto>();
        CreateMap <WorkflowType, WorkflowTypeDto>();
        CreateMap <Models.Entities.StockTicket, StockTicketDto>();
    }
}
