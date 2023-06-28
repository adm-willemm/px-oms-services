namespace OMS.WMS.Domain.CaseManagement.Data.Commands;

public class ActionCaseCommand : WMS.Data.Interfaces.ICommand
{
    public CaseManagementActionEnum Action { get; set; } = 0;
    public Models.CRMCaseStatusDto NewStatus { get; set; } = new Models.CRMCaseStatusDto();
    public Guid CRMCaseId { get; set; }
    /// <summary>
    /// User being assigned-to or the User actioning(open/close) the case
    /// </summary>
    public Guid ContextUserId { get; set; }
    public Guid ModifiedByUserId { get; set; }
    public DateTimeOffset ModifiedDate { get; set; }
}
