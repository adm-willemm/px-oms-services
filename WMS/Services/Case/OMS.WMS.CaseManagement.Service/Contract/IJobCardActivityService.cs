using BuildingBlocks.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace OMS.WMS.CaseManagement.Service.Contract;

public interface IJobCardActivityService
{
    #region Job Card Activity

    Task<JobCardActivity?> GetJobCardActivityByIdAsync(Guid Id);

    Task<JobCardActivity?> GetJobCardActivityByJobCardTypeIdAsync(int Id);

    #endregion

    #region Job Card Activity Item

    Task<IEnumerable<JobCardActivityItem>> GetJobCardActivityItemsByJobCardActivityIdAsync(Guid Id);


    #endregion

    #region Job Card Activity Response
    Task<bool> VerifyJobCardActivityResponseExistsAsync(Guid JobCardId, Guid JobCardActivityId);

    Task<JobCardActivityResponse> CreateJobCardActivityResponsesAsync(JobCardActivityResponseInputModel model);

    Task<bool> UpdateJobCardActivityResponsesAsync(JobCardActivityResponseInputModel model);

    #endregion

    #region Job Card Activity Item Responses

    Task<IEnumerable<JobCardActivityItemResponse>> GetJobCardActivityItemResponsesByJobCardIdAsync(Guid Id);

    #endregion
}
