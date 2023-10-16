namespace OMS.WMS.Company.Data.Requests.RetailerNotes;

public class CreateRetailerNoteRequest
{
    public string Description { get; set; } = null!;
    public Guid RetailerId { get; set; }
}