
namespace OMS.WMS.Approval.Domain.Services;

public interface IApprovalService
{
    Task<bool> SubmitStockTicket(Guid stid, CancellationToken token = default);
}
