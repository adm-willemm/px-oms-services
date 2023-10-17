namespace OMS.WMS.Company.Data.Requests.RetailerNotes;

public class CreateRetailerNoteRequest
{
    public string Description { get; set; } = null!;
    public Guid RetailerId { get; set; }
    private readonly bool isActive;
    public bool IsActive
    {
        get { return isActive; }
    }
    private readonly bool isDeleted;
    public bool IsDeleted
    {
        get { return isDeleted; }
    }
    public CreateRetailerNoteRequest()
    {
        isActive = true;
        isDeleted = false;
    }
}