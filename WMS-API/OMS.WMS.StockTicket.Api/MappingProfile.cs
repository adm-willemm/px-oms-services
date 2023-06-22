
using AutoMapper;

namespace OMS.WMS.StockTicket.Api;

public class MappingProfile : Profile
{
	public MappingProfile()
	{
        CreateMap<Models.Entities.StockTicket, Models.StockTicketDto>();
        CreateMap<Models.Entities.StockTicketApproval, Models.StockTicketApprovalDto>();
        CreateMap<Models.Entities.StockTicketItem, Models.StockTicketItemDto>();
        CreateMap<Models.Entities.StockTicketStatus, Models.StockTicketStatusDto>();
        CreateMap<Models.Entities.StockTicketStatusChange, Models.StockTicketStatusChangeDto>();
        CreateMap<Models.Entities.StockTicketType, Models.StockTicketTypeDto>();
        CreateMap<Models.Entities.StockTicketWorkflow, Models.StockTicketWorkflowDto>();
    }
}
