using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Enums;

namespace OMS.WMS.Utilities.Api.Infrastructure.Models.Requests
{
    public record CreateDocumentInputModel : BaseInputModel
    {
        public DocumentCategoryEnum DocumentCategoryId { get; set; }
        public int DocumentTypeId { get; set; }
        public string? Description { get; set; }
        public string? Comment { get; set; }
        public string? FileName { get; set; }
        public string? MimeType { get; set; }
        public string? HashSignature { get; set; }
        public Guid ReferenceNo { get; set; }
        public Guid EncryptionSalt { get; set; }
        public string? StorageDirectory { get; set; }
        public string? SourcedFrom { get; set; }

    }
}
