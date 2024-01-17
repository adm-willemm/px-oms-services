using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.Workflow.Domain.Models.Queries;

public record GetStockTicketWorkflowsByProcessTypeCodeAndFromStatusIdQuery(string ProcessTypeCode, int FromStatusId) : IRequest<OMSResponse> { }