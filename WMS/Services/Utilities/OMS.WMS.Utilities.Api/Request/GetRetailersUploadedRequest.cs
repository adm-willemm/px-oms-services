namespace OMS.WMS.Utilities.Api.Request
{
    public class GetRetailersUploadedRequest
    {
        public Filters.GetRetailersUploadedFilter Filter { get; set; } = new Filters.GetRetailersUploadedFilter();
        public BuildingBlocks.Domain.Models.PaginationModel Pagination { get; set; } = new BuildingBlocks.Domain.Models.PaginationModel();
    }
}
