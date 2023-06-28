
using AutoMapper;
using BuildingBlocks.Domain.Entities.StockTicketEntities;
using BuildingBlocks.Domain.Models.Request.ApprovalRequests;
using BuildingBlocks.Domain.Models.Request.StockTicketRequests;

namespace OMS.WMS.StockTicket.Api;

public class MappingProfile : Profile
{
	public MappingProfile()
	{
        CreateMap<BuildingBlocks.Domain.Entities.StockTicketEntities.StockTicket, StockTicketDto>();
        CreateMap<StockTicketApproval, StockTicketApprovalDto>();
        CreateMap<StockTicketItem, StockTicketItemDto>();
        CreateMap<StockTicketStatus, StockTicketStatusDto>();
        CreateMap<StockTicketStatusChange, StockTicketStatusChangeDto>();
        CreateMap<StockTicketType, StockTicketTypeDto>();
        CreateMap<StockTicketWorkflow, StockTicketWorkflowDto>();
    }
}
