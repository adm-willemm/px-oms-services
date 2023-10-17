namespace OMS.WMS.Company.Data.Requests.RetailerNotes;

public class UpdateRetailerNoteRequest
{
    public Guid RetailerNoteId { get; set; }
    public string Description { get; set; }
    public Guid RetailerId { get; set; }
}