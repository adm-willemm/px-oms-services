using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.Workflow.Service.Query.StockTicket;

public record GetStockTicketWorkflowsByProcessTypeCodeAndFromStatusIdQuery(string ProcessTypeCode, int FromStatusId) : IRequest<OMSResponse> { }