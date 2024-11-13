using BuildingBlocks.Domain.Models;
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
}
