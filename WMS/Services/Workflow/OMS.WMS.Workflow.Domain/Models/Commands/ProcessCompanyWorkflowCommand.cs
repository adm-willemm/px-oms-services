
using BuildingBlocks.Domain.Models.Response;

namespace OMS.WMS.Workflow.Domain.Models.Commands;

public record ProcessCompanyWorkflowCommand(Guid cid, int actid, Guid uid) : MediatR.IRequest<OMSResponse> { }
