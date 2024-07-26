namespace OMS.WMS.Utilities.Api.Request
{
    public class GetRetailersUploadedRequest
    {
        public Guid? modifiedBy { get; set; } = default(Guid?);
        public BuildingBlocks.Domain.Models.PaginationModel Pagination { get; set; } = new BuildingBlocks.Domain.Models.PaginationModel();
    }
}
