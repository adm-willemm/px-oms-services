
namespace OMS.WMS.Mobile.Domain.Models;

public class GetDevicesRequest
{
    public BuildingBlocks.Domain.Models.PaginationModel Pagination { get; set; } = new BuildingBlocks.Domain.Models.PaginationModel();
    public GetDevicesFilter Filter { get; set; } = new GetDevicesFilter();
}