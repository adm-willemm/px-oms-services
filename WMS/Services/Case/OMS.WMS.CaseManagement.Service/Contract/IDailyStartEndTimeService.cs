using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;

namespace OMS.WMS.CaseManagement.Service.Contract;

public interface IDailyStartEndTimeService
{
    #region Daily Start End Time
    Task<DailyStartEndTime> CreateDailyStartEndTimeAsync(DailyStartEndTime dailyStartEndTime);
    Task<bool> DeleteDailyStartEndTimeAsync(Guid Id);
    Task<DailyStartEndTime?> GetDailyStartEndTimeByIdAsync(Guid Id);
    Task<PageData<DailyStartEndTime>> GetDailyStartEndTimesAsync(PaginationModel Pagination, Filters.GetDailyStartEndTimeFilter filter, CancellationToken token = default);
    Task<bool> UpdateDailyStartEndTimeAsync(DailyStartEndTime dailyStartEndTime);

    Task<bool> VerifyDailyStartEndTimeExistsAsync(DailyStartEndTime dailyStartEndTime);

    Task<DailyStartEndTime?> GetDailyStartEndTimeByCurrentDateAndFAIdAndVehicleRegNoAsync(DateTime CurrentDate, Guid FAId, string VehicleRegNo);


    #endregion
}
