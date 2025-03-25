
namespace OMS.WMS.Approval.Domain.Services;

public interface IApprovalService
{
    //Task<bool> AutoApproveStockTicket(Guid stid, CancellationToken token = default);
    Task<bool> SubmitStockTicket(Guid stid, Guid userId, CancellationToken token = default);
}
