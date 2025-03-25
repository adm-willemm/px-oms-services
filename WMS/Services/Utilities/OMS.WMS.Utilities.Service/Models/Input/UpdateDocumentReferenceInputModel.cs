using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Enums;

namespace OMS.WMS.Utilities.Service.Models.Input
{
    public record UpdateDocumentReferenceInputModel : BaseInputModel
    {
        public Guid CompanyId { get; set; }
        public Guid DocumentId { get; set; }
        public string? DocumentReference { get; set; }

    }
}
