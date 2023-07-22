namespace OMS.WMS.Retailer.Data.Responses.Companies
{
    public class CompanyAddressesResponse
    {
        public Guid CompanyId { get; set; }
        public Guid AddressId { get; set; }
        public int AddressTypeId { get; set; }
        public bool IsPrimary { get; set; }
    }
}
