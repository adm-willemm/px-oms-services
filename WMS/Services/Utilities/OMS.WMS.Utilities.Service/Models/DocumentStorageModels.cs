using Azure.Core;
using BuildingBlocks.Domain.Enums;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace OMS.WMS.Utilities.Service.Models;

public class DocumentStorageResponse
{
    /// <summary>
    /// companies or crm-cases storage directory
    /// </summary>
    public DocumentUploadContextEnum StorageContext { get; set; }
    public Guid ReferenceId { get; internal set; }
    public bool HasErrors { get; internal set; }
    [JsonIgnore]
    public Exception? Exception { get; set; } = null;
    public DocumentStorageItem[] DocumentStorageItems { get; set; } = new DocumentStorageItem[] { };
}
public class DocumentStorageRequest
{
    /// <summary>
    /// companies or crm-cases storage directory
    /// </summary>
    public DocumentUploadContextEnum StorageContext { get; set; } = DocumentUploadContextEnum.UnSpecified;
    public string FolderName => Enum.GetName(typeof(BuildingBlocks.Domain.Enums.DocumentUploadContextEnum), this.StorageContext);
    public string RootPath { get; set; } = "";
    /// <summary>
    /// company-id or crm-case-id
    /// </summary>
    public Guid ReferenceId { get; set; } = Guid.Empty;
    public DocumentStorageItem[] DocumentStorageItems { get; set; } = new DocumentStorageItem[] { };
}
public class DocumentStorageItem
{
    public Guid? DocumentId { get; set; }
    public Guid? ReferenceId { get; set; }
    public string StorePath { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please provide a document.")]
    public string Base64Content { get; set; } = null!;
    public string MimeType { get; set; } = "";
    public string HashId { get; set; } = "";
    public string FileName { get; set; } = "";
    public int DocumentTypeId { get; set; } = 0;

    public int DocumentCategoryId { get; set; } = 0;
    public string Description { get; set; } = "";
    public string Comment { get; set; } = "";
    public Guid UploadedBy { get; set; } = Guid.Empty;

    [JsonIgnore]
    public Exception? Exception { get; set; } = null;

    public string SourcedFrom { get; set; } = "";
}
