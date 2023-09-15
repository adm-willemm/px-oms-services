using BuildingBlocks.Domain.Enums;

namespace OMS.WMS.Utilities.Api.Request
{
    public class DocumentsUploadRequest
    {
        public string? Comment { get; set; }
        public string? Description { get; set; }
        public int DocumentTypeId { get; set; }
        public FoldersEnum FolderId { get; set; }
        public IFormFileCollection? Files { get; set; }
    }
}
