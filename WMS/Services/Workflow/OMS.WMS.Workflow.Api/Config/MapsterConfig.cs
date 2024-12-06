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
                .Map(dest => dest.ActionModel, src => src.ActionModel)
                .Map(dest => dest.EntityCode, src => src.EntityCode)
                .Map(dest => dest.EntityReferenceId, src => src.EntityReferenceId)
                .Map(dest => dest.EntityVersionId, src => src.EntityVersionId)
                .Map(dest => dest.ODOReading, src => src.ODOReading)
                .Map(dest => dest.AssignedToId, src => src.AssignedToId)
                .Map(dest => dest.GPSCoOrdinates, src => src.GPSCoOrdinates)
                .Map(dest => dest.JobCardResolutionType1Id, src => src.JobCardResolutionType1Id)
                .Map(dest => dest.JobCardResolutionType2Id, src => src.JobCardResolutionType2Id)
                .Map(dest => dest.JobCardResolutionType3Id, src => src.JobCardResolutionType3Id)
                .Map(dest => dest.Comment, src => src.Comment)
                .Map(dest => dest.Created, src => src.Created);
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
