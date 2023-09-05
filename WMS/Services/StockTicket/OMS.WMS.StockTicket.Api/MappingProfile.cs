using AutoMapper;
using Entities = BuildingBlocks.Domain.Entities;
using Models = BuildingBlocks.Domain.Models;

namespace OMS.WMS.StockTicket.Api;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Entities.StockTicket, Models.StockTicketDto>();
        CreateMap<Entities.StockTicketApproval, Models.StockTicketApprovalDto>();
        CreateMap<Entities.StockTicketItem, Models.StockTicketItemDto>();
        CreateMap<Entities.StockTicketStatus, Models.StockTicketStatusDto>();
        CreateMap<Entities.StockTicketStatusChange, Models.StockTicketStatusChangeDto>();
        CreateMap<Entities.StockTicketType, Models.StockTicketTypeDto>();
        CreateMap<Entities.StockTicketWorkflow, Models.StockTicketWorkflowDto>();
    }
}
