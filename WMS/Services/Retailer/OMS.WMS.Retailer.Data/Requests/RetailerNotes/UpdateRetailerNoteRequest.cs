namespace OMS.WMS.Retailer.Data.Requests.RetailerNotes;

public class UpdateRetailerNoteRequest
{
    public Guid RetailerNoteId { get; set; }
    public string Description { get; set; }
}