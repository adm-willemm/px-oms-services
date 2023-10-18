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
            includeProperties: "CRMCase,CurrentStatus,JobCardCaseDetail,JobCardType,JobCardStatusChanges"
        );
        return crmCase;
    }

    public async Task<PageData<JobCard>> GetJobCardsByFilterAsync(GetJobCardByFiltersInputModel filters) 
    {
        Expression<Func<JobCard, bool>> filter = p => (!p.IsDeleted && p.IsActive);

        if (filters.CurrentStatusIds.IsNotNullOrEmpty())
        {
            var jobCardStatusIdsArray = filters.CurrentStatusIds.Split(',').Select(int.Parse);
            filter = filter.And(p => jobCardStatusIdsArray.Contains(p.CurrentStatusId)); 
        }
        
        if (filters.JobCardTypeIds.IsNotNullOrEmpty())
        {
            var jobCardTypeIdsArray = filters.JobCardTypeIds.Split(',').Select(int.Parse);
            filter = filter.And(p => jobCardTypeIdsArray.Contains(p.JobCardTypeId)); 
        }

        if (filters.AssignedToId.IsNotNullOrEmpty())
        {
            filter = filter.And(p => p.AssignedToId == filters.AssignedToId);
        }

        if (filters.Search.IsNotNullOrEmpty())
        {
            filter = filter.And(p => p.Id.ToString().Contains(filters.Search));
        }

        // Include related entities in the query
        var jobCards = await _jobCardRepository.GetFilteredAndPagedAsync(
            filter,
            filters.PageNumber,
            filters.PageSize,
            includeProperties: "CRMCase,CurrentStatus,JobCardCaseDetail,JobCardType,JobCardStatusChanges",
            "Created"
        );

        return jobCards;
    }

    public async Task<PageData<JobCard>> GetJobCardsForExportByFilterAsync(JobCardCsvExportInputModel filters) 
    {
        Expression<Func<JobCard, bool>> filter = p => (!p.IsDeleted && p.IsActive);

        if (filters.CurrentStatusIds.IsNotNullOrEmpty())
        {
            var jobCardStatusIdsArray = filters.CurrentStatusIds.Split(',').Select(int.Parse);
            filter = filter.And(p => jobCardStatusIdsArray.Contains(p.CurrentStatusId));
        }

        if (filters.JobCardTypeIds.IsNotNullOrEmpty())
        {
            var jobCardTypeIdsArray = filters.JobCardTypeIds.Split(',').Select(int.Parse);
            filter = filter.And(p => jobCardTypeIdsArray.Contains(p.JobCardTypeId));
        }

        if (filters.IsActive.IsNotNull())
        {
            filter = filter.And(p => p.IsActive == filters.IsActive);
        }

        // Include related entities in the query
        var jobCards = await _jobCardRepository.GetFilteredAndPagedAsync(
            filter,
            filters.PageNumber,
            filters.PageSize,
            includeProperties: "CRMCase,CurrentStatus,JobCardCaseDetail,JobCardType",
            "Created"
        );

        return jobCards;
    }

    #endregion

}