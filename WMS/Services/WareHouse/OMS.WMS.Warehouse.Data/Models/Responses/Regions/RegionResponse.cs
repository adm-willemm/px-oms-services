namespace OMS.WMS.Warehouse.Data.Models.Responses.Regions;

public class RegionResponse
{
    public Guid Id { get; set; }

    public int CountryId { get; set; }

    public string Code { get; set; } = null!;

    public string Description { get; set; } = null!;

    public int ProvinceId { get; set; }

    public string? SubDistrict { get; set; }

    public string? MagisterialDistrict { get; set; }

    public string? PostalCode { get; set; }

    public int? mig_mag_district_id { get; set; }

    public int? mig_district_id { get; set; }
}