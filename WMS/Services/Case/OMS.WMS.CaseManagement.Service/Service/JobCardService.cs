
using Microsoft.EntityFrameworkCore;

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

    public async Task<JobCard?> GetJobCardAsync(Guid jobCardId) 
        => await _jobCardRepository.GetByKeyAsync(
                                    filter => filter.IsActive && filter.Id == jobCardId);    
    
    public async Task<JobCard?> GetJobCardByIdAsync(Guid jobCardId) 
        => await _jobCardRepository.GetByKeyAsync(
                                    filter => filter.IsActive && filter.Id == jobCardId,
                                    query => query.Include(e => e.CRMCase)
                                                .Include(e => e.CurrentStatus)
                                                .Include(e => e.JobCardCaseDetail)
                                                .Include(e => e.JobCardType)
                                                .Include(e => e.JobCardStatusChanges)
                                                .Include(e => e.JobCardOperatingTimes));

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
        return await _jobCardRepository.GetPagedAsync(
            pagination: new BuildingBlocks.Domain.Models.PaginationModel { Page = filters.PageNumber, PageSize = filters.PageSize },
            filter,
            includeFunc: query => query.Include(e => e.CRMCase)
                                    .Include(e => e.CurrentStatus)
                                    .Include(e => e.JobCardCaseDetail)
                                    .Include(e => e.JobCardType)
                                    .Include(e => e.JobCardStatusChanges)
                                    .Include(e => e.JobCardOperatingTimes),
            orderBy: "Created");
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

        return await _jobCardRepository.GetPagedAsync(
                                new BuildingBlocks.Domain.Models.PaginationModel { Page = filters.PageNumber, PageSize = filters.PageSize },
                                filter: filter,
                                includeFunc: query => query.Include(e => e.CRMCase)
                                                            .Include(e => e.CurrentStatus)
                                                            .Include(e => e.JobCardCaseDetail)
                                                            .Include(e => e.JobCardType),
                                orderBy: "Created");
    }

    #endregion

}