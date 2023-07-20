namespace OMS.WMS.Retailer.Data.Requests.Address;

public class CreateAddressRequest
{
    public int AddressTypeId { get; set; }
    public Guid RegionId { get; set; }

    public string Line1 { get; set; } = null!;

    public string Line2 { get; set; } = null!;

    public string Line3 { get; set; } = null!;

    public string Line4 { get; set; } = null!;

    public string PostalCode { get; set; } = null!;

    public string City { get; set; }

    public string GPSCoOrdinates { get; set; } = null!;

    public string LinkId { get; set; } = null!;
}