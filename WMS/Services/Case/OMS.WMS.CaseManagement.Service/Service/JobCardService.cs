namespace OMS.WMS.CaseManagement.Service.Service;

public sealed class JobCardService : IJobCardService   
{
    private readonly IRepositoryService<JobCard> _jobCardRepository;
    private readonly IRepositoryService<JobCardCaseDetail> _jobCardCaseDetailRepository;

    public JobCardService(IRepositoryService<JobCard> jobCardRepository, IRepositoryService<JobCardCaseDetail> jobCardCaseDetailRepository)
    {
        _jobCardRepository = jobCardRepository;
        _jobCardCaseDetailRepository = jobCardCaseDetailRepository;
    }

    #region JobCard 
    public async Task<SpResponse> CreateJobCardAsync(JobCard jobCard)
    {
        var result = await _jobCardRepository.CreateAsync(jobCard);
        return result.GetSpCreateResponse<JobCard>();
    }

    public async Task<SpResponse> UpdateJobCardAsync(JobCard jobCard)  
    {
        var result = await _jobCardRepository.UpdateEntityAsync(jobCard);
        return result.GetSpUpdateResponse<JobCard>();
    }
    public async Task<SpResponse> DeleteJobCardAsync(JobCard jobCard) 
    {
        var result = await _jobCardRepository.UpdateEntityAsync(jobCard);
        return result.GetSpDeleteResponse<JobCard>();
    }

    public async Task<JobCard?> GetJobCardByIdAsync(Guid jobCardId)   
    {
        Expression<Func<JobCard, bool>> filter = p => (!p.IsDeleted && p.IsActive && p.Id == jobCardId);

        // Include related entities in the query
        var crmCase = await _jobCardRepository.GetByIdAsync(
            filter,
            includeProperties: "CRMCaseProblemType,CRMCasePriority,CRMCaseCategory,CRMCaseRequestType,CRMCaseType,CRMCaseResolutionType,CRMCaseServiceType,CRMCaseProblemReason,CRMCaseStatus,Company"
        );
        return crmCase;
    }

    public async Task<IEnumerable<JobCard>> GetJobCardsByFilterAsync(GetJobCardByFiltersInputModel filters) 
    {
        Expression<Func<JobCard, bool>> filter = p => (!p.IsDeleted && p.IsActive);

        if (!string.IsNullOrWhiteSpace(filters.JobCardTypeIds))
        {
            var jobCardTypeIdsArray = filters.JobCardTypeIds.Split(',').Select(int.Parse);
            filter = filter.And(p => jobCardTypeIdsArray.Contains(p.JobCardTypeId)); 
        }

        //if (!string.IsNullOrWhiteSpace(filters.Search))
        //{
        //    filter = filter.And(p => p.JobCardOperatingTimes.Contains(filters.Search));
        //}

        // Include related entities in the query
        var crmCases = await _jobCardRepository.GetFilteredAndPagedAsync(
            filter,
            filters.PageNumber,
            filters.PageSize,
            includeProperties: "CRMCaseProblemType,CRMCasePriority,CRMCaseCategory,CRMCaseRequestType,CRMCaseType,CRMCaseResolutionType,CRMCaseServiceType,CRMCaseProblemReason,CRMCaseStatus,Company",
            "Created"
        );

        return crmCases;
    }

    #endregion

}