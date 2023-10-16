using BuildingBlocks.Domain.Enums;
using OMS.WMS.CaseManagement.Service.Models.Input;
using OMS.WMS.CaseManagement.Service.Models.Output;
using System.Reflection;

namespace OMS.WMS.CaseManagement.Api.Mapping
{
    public static class MapsterConfig
    {
        public static void RegisterMapsterConfiguration(this IServiceCollection services)
        {
            TypeAdapterConfig<CreateCaseInputModel, CRMCase>
                .NewConfig()
                .Map(dest => dest.CRMCaseCategoryId, src => src.CaseCategoryId)
                .Map(dest => dest.CRMCasePriorityId, src => src.CasePriorityId)
                .Map(dest => dest.CRMCaseProblemReasonId, src => src.CaseProblemReasonId)
                .Map(dest => dest.CRMCaseProblemTypeId, src => src.CaseProblemTypeId)
                .Map(dest => dest.CRMCaseRequestTypeId, src => src.CaseRequestTypeId)
                .Map(dest => dest.CRMCaseResolutionTypeId, src => src.CaseResolutionTypeId)
                .Map(dest => dest.CRMCaseServiceTypeId, src => src.CaseServiceTypeId)
                .Map(dest => dest.CRMCaseTypeId, src => src.CaseTypeId)
                .Map(dest => dest.CRMCaseProblemReasonOther, src => src.CaseProblemReasonOther)
                .Map(dest => dest.CRMCaseProblemTypeOther, src => src.CaseProblemTypeOther)
                .Map(dest => dest.CRMCaseResolutionTypeOther, src => src.CaseResolutionTypeOther);

            TypeAdapterConfig<UpdateCaseInputModel, CRMCase>
                .NewConfig()
                .Map(dest => dest.CRMCaseCategoryId, src => src.CaseCategoryId)
                .Map(dest => dest.CRMCasePriorityId, src => src.CasePriorityId)
                .Map(dest => dest.CRMCaseProblemReasonId, src => src.CaseProblemReasonId)
                .Map(dest => dest.CRMCaseProblemTypeId, src => src.CaseProblemTypeId)
                .Map(dest => dest.CRMCaseRequestTypeId, src => src.CaseRequestTypeId)
                .Map(dest => dest.CRMCaseResolutionTypeId, src => src.CaseResolutionTypeId)
                .Map(dest => dest.CRMCaseServiceTypeId, src => src.CaseServiceTypeId)
                .Map(dest => dest.CRMCaseTypeId, src => src.CaseTypeId)
                .Map(dest => dest.CRMCaseProblemReasonOther, src => src.CaseProblemReasonOther)
                .Map(dest => dest.CRMCaseProblemTypeOther, src => src.CaseProblemTypeOther)
                .Map(dest => dest.CRMCaseResolutionTypeOther, src => src.CaseResolutionTypeOther);

            TypeAdapterConfig<DeleteCaseInputModel, CRMCase>
                  .NewConfig()
                  .Map(dest => dest.Id, src => src.CaseId).TwoWays();

            TypeAdapterConfig<AddCaseNoteInputModel, CRMCaseNote>
                .NewConfig()
                .Map(dest => dest.CRMCaseId, src => src.CaseId)
                .Map(dest => dest.Description, src => src.Note);

            TypeAdapterConfig<UpdateCaseNoteInputModel, CRMCaseNote>
                .NewConfig()
                .Map(dest => dest.Description, src => src.Note);

            TypeAdapterConfig<DeleteCaseNoteInputModel, CRMCaseNote>
                 .NewConfig()
                 .Map(dest => dest.Id, src => src.NoteId).TwoWays();

            TypeAdapterConfig<CRMCaseNote, CrmCaseNoteOutputModel>
                 .NewConfig()
                 .Map(dest => dest.NoteId, src => src.Id)
                 .Map(dest => dest.Note, src => src.Description);

            TypeAdapterConfig<CRMCase, CrmCaseOutputModel>
                 .NewConfig()
                 .Map(dest => dest.CRMCaseCategory, src => src.CRMCaseCategory)
                 .Map(dest => dest.Id, src => src.Id)
                 .Map(dest => dest.CRMCasePriority, src => src.CRMCasePriority)
                 .Map(dest => dest.CRMCaseProblemType, src => src.CRMCaseProblemType);

            TypeAdapterConfig<CrmCaseOutputModel, CreateJobCardInputModel>
                 .NewConfig()
                 .Map(dest => dest.CRMCaseId, src => src.Id)
                 .Map(dest => dest.JobCardTypeId, src => JobCardTypeEnum.ServiceCall)
                 .Map(dest => dest.CurrentStatusId, src => JobCardStatusEnum.Assigned)
                 .Map(dest => dest.AssignedToId, src => src.CRMCaseAssignedToUser!.PersonId);

            TypeAdapterConfig<CrmCaseOutputModel, CrmJobCardCaseDetail>
                 .NewConfig()
                 .Map(dest => dest.RetailerId, src => src.CompanyId)
                 .Map(dest => dest.ProblemDetail, src => src.ProblemDetail)
                 .Map(dest => dest.CompanyName, src => src.Company.CompanyName)
                 .Map(dest => dest.ProblemDescription, src => src.Description)
                 .Map(dest => dest.AddressRegionId, src => src.CompanyAddress.RegionId)
                 .Map(dest => dest.AddressLine1, src => src.CompanyAddress.Line1)
                 .Map(dest => dest.AddressLine2, src => src.CompanyAddress.Line2)
                 .Map(dest => dest.AddressLine3, src => src.CompanyAddress.Line3)
                 .Map(dest => dest.AddressLine4, src => src.CompanyAddress.Line4)
                 .Map(dest => dest.AddressRegionId, src => src.CompanyAddress.PostalCode)
                 .Map(dest => dest.AddressCity, src => src.CompanyAddress.City)
                 .Map(dest => dest.GPSCoOrdinates, src => src.CompanyAddress.GPSCoOrdinates);

            TypeAdapterConfig.GlobalSettings.Default.IgnoreNullValues(true);
            TypeAdapterConfig.GlobalSettings.Scan(Assembly.GetExecutingAssembly());
        }
    }
}
