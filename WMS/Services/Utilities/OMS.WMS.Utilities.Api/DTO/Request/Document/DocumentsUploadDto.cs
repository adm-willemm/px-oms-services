using BuildingBlocks.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace OMS.WMS.Utilities.Api.DTO.Request.Document
{
    public class DocumentsUploadDto
    {
        public string? Comment { get; set; }
        public string? Description { get; set; }
        public int DocumentTypeId { get; set; }
        public FoldersEnum FolderName { get; set; }

        [Required(ErrorMessage = "Please provide a document.")]
        public IFormFileCollection Files { get; set; }
    }
}
