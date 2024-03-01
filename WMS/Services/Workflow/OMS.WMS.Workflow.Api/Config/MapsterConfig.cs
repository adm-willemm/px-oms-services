using Mapster;

namespace OMS.WMS.Workflow.Api.Config;

public static class MapsterConfig
{
    public static void RegisterMapsterConfiguration(this IServiceCollection services)
    {
        TypeAdapterConfig<Workflow.Domain.Models.Requests.ProcessWorkflowItemRequest, Workflow.Domain.Models.Requests.ProcessWorkflowItemJson>.NewConfig()
                .Map(dest => dest.ContextId, src => src.ContextId)
                .Map(dest => dest.CurrentUserId, src => src.CurrentUserId)
                .Map(dest => dest.WorkflowActionId, src => src.WorkflowActionId)
                .Map(dest => dest.ActionModel, src => src.ActionModel);
        TypeAdapterConfig<Workflow.Domain.Models.Requests.ProcessApprovalRequest, Workflow.Domain.Models.Requests.ProcessApprovalRequestJson>.NewConfig()
                .Map(dest => dest.WFTypeCode, src => src.WFTypeCode)
                .Map(dest => dest.ContextId, src => src.ContextId)
                .Map(dest => dest.Note, src => src.Note)
                .Map(dest => dest.CurrentUserId, src => src.CurrentUserId)
                .Map(dest => dest.ApprovalHeaderId, src => src.ApprovalHeaderId)
                .Map(dest => dest.ApprovalEvidenceId, src => src.ApprovalEvidenceId)
                .Map(dest => dest.StatusId, src => src.StatusId);
    }
}
