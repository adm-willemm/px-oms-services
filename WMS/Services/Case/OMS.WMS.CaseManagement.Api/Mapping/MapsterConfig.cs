using BuildingBlocks.Domain.Entities;
using OMS.WMS.CaseManagement.Service.Models.Input;
using System.Reflection;

namespace OMS.WMS.CaseManagement.Api.Mapping
{
    public static class MapsterConfig
    {
        public static void RegisterMapsterConfiguration(this IServiceCollection services)
        {
            TypeAdapterConfig<CRMCase, CreateCaseInputModel>
                .NewConfig()
                .Map(dest => dest.CaseCategoryId, src => src.CRMCaseCategoryId)
                .Map(dest => dest.CasePriorityId, src => src.CRMCasePriorityId)
                .Map(dest => dest.CaseProblemReasonId, src => src.CRMCaseProblemReasonId)
                .Map(dest => dest.CaseProblemTypeId, src => src.CRMCaseProblemTypeId)
                .Map(dest => dest.CaseRequestTypeId, src => src.CRMCaseRequestTypeId)
                .Map(dest => dest.CaseResolutionTypeId, src => src.CRMCaseResolutionTypeId)
                .Map(dest => dest.CaseServiceTypeId, src => src.CRMCaseServiceTypeId)
                .Map(dest => dest.CaseTypeId, src => src.CRMCaseTypeId)
                .Map(dest => dest.CaseProblemReasonOther, src => src.CRMCaseProblemReasonOther)
                .Map(dest => dest.CaseProblemTypeOther, src => src.CRMCaseProblemTypeOther)
                .Map(dest => dest.CaseResolutionTypeOther, src => src.CRMCaseResolutionTypeOther);

            TypeAdapterConfig<CRMCase, UpdateCaseInputModel>
                .NewConfig()
                .Map(dest => dest.CaseCategoryId, src => src.CRMCaseCategoryId)
                .Map(dest => dest.CasePriorityId, src => src.CRMCasePriorityId)
                .Map(dest => dest.CaseProblemReasonId, src => src.CRMCaseProblemReasonId)
                .Map(dest => dest.CaseProblemTypeId, src => src.CRMCaseProblemTypeId)
                .Map(dest => dest.CaseRequestTypeId, src => src.CRMCaseRequestTypeId)
                .Map(dest => dest.CaseResolutionTypeId, src => src.CRMCaseResolutionTypeId)
                .Map(dest => dest.CaseServiceTypeId, src => src.CRMCaseServiceTypeId)
                .Map(dest => dest.CaseTypeId, src => src.CRMCaseTypeId)
                .Map(dest => dest.CaseProblemReasonOther, src => src.CRMCaseProblemReasonOther)
                .Map(dest => dest.CaseProblemTypeOther, src => src.CRMCaseProblemTypeOther)
                .Map(dest => dest.CaseResolutionTypeOther, src => src.CRMCaseResolutionTypeOther);

           TypeAdapterConfig<CRMCase, DeleteCaseInputModel>
                 .NewConfig()
                 .Map(dest => dest.CaseId, src => src.Id);

            TypeAdapterConfig<CRMCaseNote, AddCaseNoteInputModel>
                .NewConfig()
                .Map(dest => dest.CaseId, src => src.CRMCaseId)
                .Map(dest => dest.Note, src => src.Description); 
            
            TypeAdapterConfig<CRMCaseNote, UpdateCaseNoteInputModel>
                .NewConfig()
                .Map(dest => dest.NoteId, src => src.Id)
                .Map(dest => dest.Note, src => src.Description);

            TypeAdapterConfig<CRMCaseNote, DeleteCaseNoteInputModel>
                 .NewConfig()
                 .Map(dest => dest.NoteId, src => src.Id);

            TypeAdapterConfig.GlobalSettings.Default.IgnoreNullValues(true);
            TypeAdapterConfig.GlobalSettings.Scan(Assembly.GetExecutingAssembly());
        }
    }
}
