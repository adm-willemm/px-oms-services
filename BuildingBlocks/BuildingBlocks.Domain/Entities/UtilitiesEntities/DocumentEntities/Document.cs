using BuildingBlocks.Domain.Entities.CaseEntities;
using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities.UtilitiesEntities.DocumentEntities;

public partial class Document
{
    public Guid Id { get; set; }

    public int DocumentCategoryId { get; set; }

    public int DocumentTypeId { get; set; }

    public string Description { get; set; } = null!;

    public string? Comment { get; set; }

    public string FileName { get; set; } = null!;

    public string MimeType { get; set; } = null!;

    public string? HashSignature { get; set; }

    public Guid ReferenceNo { get; set; }

    public Guid EncryptionSalt { get; set; }

    public DateTimeOffset StorageDate { get; set; }

    public string StorageDirectory { get; set; } = null!;

    public string SourcedFrom { get; set; } = null!;

    public Guid UploadedBy { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<CRMCaseDocument> CRMCaseDocuments { get; } = new List<CRMCaseDocument>();

    public virtual ICollection<CompanyDocument> CompanyDocuments { get; } = new List<CompanyDocument>();

    public virtual DocumentBarcode? DocumentBarcode { get; set; }

    public virtual DocumentCategory DocumentCategory { get; set; } = null!;

    public virtual DocumentType DocumentType { get; set; } = null!;
}
