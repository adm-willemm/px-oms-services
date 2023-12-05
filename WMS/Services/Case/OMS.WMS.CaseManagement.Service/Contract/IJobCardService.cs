namespace OMS.WMS.CaseManagement.Service.Contract;

public interface IJobCardService 
{
    #region JobCard
    Task<SpResponse> CreateJobCardAsync(JobCard jobCard);
    Task<SpResponse> DeleteJobCardAsync(JobCard jobCard);
    Task<JobCard?> GetJobCardByIdAsync(Guid jobCardId);
    Task<PageData<JobCard>> GetJobCardsByFilterAsync(GetJobCardByFiltersInputModel filters);
    Task<SpResponse> UpdateJobCardAsync(JobCard jobCard);
    Task<PageData<JobCard>> GetJobCardsForExportByFilterAsync(JobCardCsvExportInputModel filters);
    Task<JobCard?> GetJobCardAsync(Guid jobCardId);
    #endregion
}
