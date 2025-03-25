using BuildingBlocks.Domain.Models.Response;
using MediatR;

namespace OMS.WMS.Workflow.Domain.Models.Queries;

public record GetJobCardWorkflowActionsQuery() : IRequest<OMSResponse> { }