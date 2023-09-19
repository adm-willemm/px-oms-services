using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace BuildingBlocks.Domain.Models.Request;

public class DocumentUploadRequest
{
    public string? Name { get; set; }

    [Required(ErrorMessage = "Please provide a document.")]
    public IFormFile? File { get; set; }
}
