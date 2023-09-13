namespace OMS.WMS.Retailer.Data.Requests.Contact;

public class UpdateAddressRequest
{
    public int AddressTypeId { get; set; }
    public Guid RegionId { get; set; }

    public string Line1 { get; set; }

    public string Line2 { get; set; }

    public string Line3 { get; set; }

    public string Line4 { get; set; }

    public string PostalCode { get; set; }

    public string City { get; set; }

    public string GPSCoOrdinates { get; set; }

    public string LinkId { get; set; }
}