using BuildingBlocks.Domain.Enums;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Infrastructure.ExtensionsManager;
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
                .Map(dest => dest.CRMCaseResolutionTypeOther, src => src.CaseResolutionTypeOther)
                .Map(dest => dest.IsCallCenterCRMCase, src => src.IsCallCenterCRMCase)
                .Map(dest => dest.CompanyContactPersonOther, src => src.CompanyContactPersonOther);

            TypeAdapterConfig<UpdateCaseInputModel, CRMCase>
                .NewConfig()
                .Map(dest => dest.Id, src => src.CaseId)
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
                .Map(dest => dest.CRMCaseResolutionTypeOther, src => src.CaseResolutionTypeOther)
                .Map(dest => dest.IsCallCenterCRMCase, src => src.IsCallCenterCRMCase)
                .Map(dest => dest.CompanyContactPersonOther, src => src.CompanyContactPersonOther);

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

            TypeAdapterConfig<CreateJobCardInputModel, JobCardOperatingTime>
                 .NewConfig()
                 .Map(dest => dest.RecordedAt, src => DateTimeOffset.UtcNow);

            TypeAdapterConfig<UpdateJobCardRequest, UpdateJobCardInputModel>
                 .NewConfig()
                 .Map(dest => dest.JobCardOperatingTime!.JobCardId, src => src.JobCardId)
                 .Map(dest => dest.JobCardOperatingTime!.JobCardStatusId, src => src.CurrentStatusId);

            TypeAdapterConfig<CrmCaseOutputModel, CrmJobCardCaseDetail>
                .NewConfig()
                .Map(dest => dest.JobCardId, src => src.Id) // assuming Id is a nullable int
                .Map(dest => dest.RetailerId, src => src.CompanyId)
                .Map(dest => dest.RouteNumber, src => "")
                .Map(dest => dest.Description, src => src.ProblemDetail ?? "")
                .Map(dest => dest.ProblemDetail, src => src.ProblemDetail ?? "")
                .Map(dest => dest.SalesRegionName, src => src.ProblemDetail ?? "")
                .Map(dest => dest.TeamName, src => src.CRMCaseAssignedToTeam.IsNotNull() ? src.CRMCaseAssignedToTeam.CRMTeam.Description : null)
                .Map(dest => dest.ProblemShortDescription, src => src.CRMCaseProblemReasonOther ?? "")
                .Map(dest => dest.ProblemTypeId, src => src.CRMCaseProblemTypeId)
                .Map(dest => dest.ProblemDescription, src => src.ProblemDetail ?? "")
                .Map(dest => dest.CompanyName, src => src.Company.IsNotNull() ? src.Company.CompanyName : "")
                .Map(dest => dest.ContactName, src => src.CompanyContactPerson != null ? $"{src.CompanyContactPerson.FirstName} {src.CompanyContactPerson.Surname} {src.CompanyContactPerson.OtherName}".Trim() : "")
                .Map(dest => dest.ContactNumber, src => src.CompanyContactPerson.IsNotNull() ? src.CompanyContactPerson.EmployeeNumber : "")
                .Map(dest => dest.AddressRegionId, src => src.CompanyAddress.IsNotNull() ? src.CompanyAddress.RegionId : null)
                .Map(dest => dest.AddressLine1, src => src.CompanyAddress.IsNotNull() ? src.CompanyAddress.Line1 : "")
                .Map(dest => dest.AddressLine2, src => src.CompanyAddress.IsNotNull() ? src.CompanyAddress.Line2 : "")
                .Map(dest => dest.AddressLine3, src => src.CompanyAddress.IsNotNull() ? src.CompanyAddress.Line3 : "")
                .Map(dest => dest.AddressLine4, src => src.CompanyAddress.IsNotNull() ? src.CompanyAddress.Line4 : "")
                .Map(dest => dest.AddressPostalCode, src => src.CompanyAddress.IsNotNull() ? src.CompanyAddress.PostalCode : "")
                .Map(dest => dest.AddressCity, src => src.CompanyAddress.IsNotNull() ? src.CompanyAddress.City : "")
                .Map(dest => dest.GPSCoOrdinates, src => src.CompanyAddress.IsNotNull() ? src.CompanyAddress.GPSCoOrdinates : "");

            TypeAdapterConfig<CancelCaseRequest, CancelCaseInputModel>
                 .NewConfig()
                 .Map(dest => dest.CaseId, src => src.CaseId)
                 .Map(dest => dest.ResolutionTypeId, src => src.ResolutionTypeId)
                 .Map(dest => dest.ResolutionTypeOther, src => src.ResolutionTypeOther)
                 .Map(dest => dest.Comment, src => src.Comment);

            TypeAdapterConfig<JobCard, JobCardOutputModel>
               .NewConfig()
               .Map(dest => dest.Id, src => src.Id)
               .Map(dest => dest.CRMCaseId, src => src.CRMCaseId)
               .Map(dest => dest.JobCardTypeId, src => src.JobCardTypeId)
               .Map(dest => dest.CurrentStatusId, src => src.CurrentStatusId)
               .Map(dest => dest.AssignedToId, src => src.AssignedToId)
               .Map(dest => dest.IsActive, src => src.IsActive)
               .Map(dest => dest.JobCardCaseDetail, src => src.JobCardCaseDetail)
               .Map(dest => dest.JobCardType, src => src.JobCardType)
               .Map(dest => dest.CurrentStatus, src => src.CurrentStatus)
               .Map(dest => dest.JobCardStatusChanges, src => src.JobCardStatusChanges)
               .Map(dest => dest.JobCardOperatingTimes, src => src.JobCardOperatingTimes)
               .Map(dest => dest.JobCardStatusChanges, src => src.JobCardStatusChanges)
               .Map(dest => dest.AssignedTo, src => src.AssignedTo)
               .Map(dest => dest.JobCardResolutionType1, src => src.JobCardResolutionType1)
               .Map(dest => dest.JobCardResolutionType1Id, src => src.JobCardResolutionType1Id)
               .Map(dest => dest.JobCardResolutionType2, src => src.JobCardResolutionType2)
               .Map(dest => dest.JobCardResolutionType2Id, src => src.JobCardResolutionType2Id)
               .Map(dest => dest.JobCardResolutionType3, src => src.JobCardResolutionType3)
               .Map(dest => dest.JobCardResolutionType3Id, src => src.JobCardResolutionType3Id);

            TypeAdapterConfig<DailyStartEndTime, DailyStartEndTimeDto>
                 .NewConfig()
                 .Map(dest => dest.Id, src => src.Id).TwoWays();

            TypeAdapterConfig.GlobalSettings.Default.IgnoreNullValues(true);
            TypeAdapterConfig.GlobalSettings.Scan(Assembly.GetExecutingAssembly());
        }
    }
}
