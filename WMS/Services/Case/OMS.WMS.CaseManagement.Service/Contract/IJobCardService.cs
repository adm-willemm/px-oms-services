using BuildingBlocks.Domain.Models;

namespace OMS.WMS.CaseManagement.Service.Contract;

public interface IJobCardService 
{
    #region JobCard
    Task<SpResponse> CreateJobCardAsync(JobCard jobCard);
    Task<SpResponse> DeleteJobCardAsync(JobCard jobCard);
    Task<JobCard?> GetJobCardById(Guid jobCardId);
    Task<PageData<JobCard>> GetJobCardsAsync(PaginationModel Pagination, Filters.GetJobCardsFilter filter, CancellationToken token = default);
    Task<SpResponse> UpdateJobCardAsync(JobCard jobCard);
    Task<PageData<JobCard>> GetJobCardsForExportByFilterAsync(JobCardCsvExportInputModel filters);
    Task<JobCard?> GetJobCardAsync(Guid jobCardId);

    Task<SpResponse> CreateJobCardOperatingTimeAsync(JobCardOperatingTime operatingTime, Guid createdBy);
    Task<SpResponse> UpdateJobCardOperatingTimeAsync(JobCardOperatingTime operatingTime);
    Task<JobCardOperatingTime?> GetJobCardOperatingTimeByIdAsync(Guid jobCardOperatingTimeId);

    Task<IEnumerable<JobCard>> GetJobCardsByCRMCaseIdAsync(Guid jobCardId);
    Task<bool> UpdateCRMCaseJobCardsByCRMCaseIdAndReAssignedToFAId(Guid crmCaseId, Guid ReAssignedToFAId);

    Task<IEnumerable<JobCardAudit>> GetJobCardAuditByIdAsync(Guid jobCardId);
    Task<JobCard?> GetJobCardByIdAsync(Guid jobCardId);
    Task<IEnumerable<JobCardStatusChange>> GetJobCardStatusChangesByIdAsync(Guid jobCardId);

    Task<IEnumerable<JobCardAuditWithStatusChangesResponse>> GetJobCardAuditWithStatusChangesByIdAsync(Guid jobCardId);

    Task<int> GetTotalAssignedJobCardsToFAByIdAsync(Guid assignedToFAId);

    Task<bool> VerifyCanStartNewJobCardAsync(Guid assignedToFAId);

    Task<IEnumerable<JobCardDocument>> GetAllJobCardDocumentsById(Guid jobCardId);

    #endregion
}
