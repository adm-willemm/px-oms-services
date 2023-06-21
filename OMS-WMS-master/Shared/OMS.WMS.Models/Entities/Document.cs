using System;
using System.Collections.Generic;

namespace OMS.WMS.Models.Entities;

public partial class Document
{
    public Guid Id { get; set; }

    public int DocumentCategoryId { get; set; }

    public int DocumentTypeId { get; set; }

    public string FileName { get; set; } = null!;

    public string MimeType { get; set; } = null!;

    public string? HashSignature { get; set; }

    public Guid ReferenceNo { get; set; }

    public Guid EncryptionSalt { get; set; }

    public DateTimeOffset StorageDate { get; set; }

    public string StorageDirectory { get; set; } = null!;

    public string SourcedFrom { get; set; } = null!;

    public Guid UploadedBy { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<CRMCaseDocument> CRMCaseDocuments { get; } = new List<CRMCaseDocument>();

    public virtual DocumentBarcode? DocumentBarcode { get; set; }

    public virtual DocumentCategory DocumentCategory { get; set; } = null!;

    public virtual DocumentType DocumentType { get; set; } = null!;

    public virtual ICollection<RetailerDocument> RetailerDocuments { get; } = new List<RetailerDocument>();

    public virtual ICollection<SupplierDocument> SupplierDocuments { get; } = new List<SupplierDocument>();

    public virtual User UploadedByNavigation { get; set; } = null!;

    public virtual ICollection<WarehouseDocument> WarehouseDocuments { get; } = new List<WarehouseDocument>();
}
