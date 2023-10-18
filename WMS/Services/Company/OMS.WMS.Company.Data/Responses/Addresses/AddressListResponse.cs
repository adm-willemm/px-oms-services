using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;

namespace OMS.WMS.Company.Data.Responses.Addresses
{
    public record AddressListResponse : PageDetails
    {
        public List<AddressDto> Addresses { get; set; }
    }
}