
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using Mapster;
using OMS.WMS.Utilities.Service.Models;


namespace OMS.WMS.Utilities.Service.Services;

public interface IDocumentService
{
    Task<CompanyDocument> InsertCompanyDocument(Guid cid, Models.DocumentStorageItem storedItem);
    Task<CRMCaseDocument> InsertCRMCaseDocument(Guid crmcid, Models.DocumentStorageItem storedItem);
    Task<IEnumerable<Document>> GetDocumentsByRefNo(Guid reference);
    Task<Document> GetDocumentById(Guid documentId);
}
public class DocumentService : IDocumentService
{
    private readonly Data.OMSWMSDbContext _context;
    private readonly IRepositoryService<Document> _repositoryService;
    public DocumentService(Data.OMSWMSDbContext ctxt, IRepositoryService<Document> repositoryService)
    {
        _context = ctxt;
        _repositoryService = repositoryService;
    }

    public async Task<IEnumerable<Document>> GetDocumentsByRefNo(Guid reference)
       => await _repositoryService.GetAsync(filter: e => e.ReferenceNo == reference);    

    public async Task<CompanyDocument> InsertCompanyDocument(Guid cid, Models.DocumentStorageItem storedItem)
    {
        /// insert new document record
        /// create company-document mapping

        var newDocument = new Document
        {
            Id = Guid.NewGuid(),
            DocumentCategoryId = storedItem.DocumentCategoryId,
            DocumentTypeId = storedItem.DocumentTypeId,
            Description = storedItem.Description,
            Comment = storedItem.Comment,
            FileName = storedItem.FileName,
            MimeType = storedItem.MimeType,
            HashSignature = storedItem.HashId,
            ReferenceNo = storedItem.ReferenceId.Value,
            StorageDate = DateTimeOffset.Now,
            StorageDirectory = storedItem.StorePath,
            UploadedBy = storedItem.UploadedBy,

            //EncryptionSalt = null,
            //StorageDirectory = "",
            //SourcedFrom = "",
            IsDeleted = false,
            IsActive = true,
            Created = DateTimeOffset.Now,
            CreatedBy = storedItem.UploadedBy,
            Modified = DateTimeOffset.Now,
            ModifiedBy = storedItem.UploadedBy
        };

        var document = await _context.Documents.AddAsync(newDocument);

        var companyDocument = new CompanyDocument
        {
            CompanyId = cid,
            DocumentId = newDocument.Id,
            ReferenceNo = storedItem.ReferenceId.Value,
        };

        var result = await _context.CompanyDocuments.AddAsync(companyDocument);

        // Add Initial Document Audit or History Record
        var documentAudit = newDocument.Adapt<DocumentAudit>();
        documentAudit.HistoryId = Guid.NewGuid();
        documentAudit.VersionId = 1;

        if (documentAudit.SourcedFrom == null)
            documentAudit.SourcedFrom = string.Empty;

        _context.DocumentAudits.Add(documentAudit);

        // Add Initial Company Document Audit or History Record
        var companyDocumentAudit = companyDocument.Adapt<CompanyDocumentAudit>();
        companyDocumentAudit.HistoryId = Guid.NewGuid();
        companyDocumentAudit.VersionId = 1;
        companyDocumentAudit.Created = documentAudit.Created;
        companyDocumentAudit.CreatedBy = documentAudit.CreatedBy;
        _context.CompanyDocumentAudits.Add(companyDocumentAudit);


        var countOfSavedEntities = await _context.SaveChangesAsync();

        return result.Entity;
    }
    public async Task<CRMCaseDocument> InsertCRMCaseDocument(Guid crmcid, DocumentStorageItem storedItem)
    {
        /// insert new document record
        /// create crm-case-document mapping
        var crmCaseDocument = new CRMCaseDocument
        {
            CRMCaseId = crmcid,
            ReferenceNo = storedItem.ReferenceId.Value,
            Document = new Document
            {
                Id = Guid.NewGuid(),
                DocumentCategoryId = storedItem.DocumentCategoryId,
                DocumentTypeId = storedItem.DocumentTypeId,
                Description = storedItem.Description,
                Comment = storedItem.Comment,
                FileName = storedItem.FileName,
                MimeType = storedItem.MimeType,
                HashSignature = storedItem.HashId,
                ReferenceNo = storedItem.ReferenceId.Value,
                StorageDate = DateTimeOffset.Now,
                UploadedBy = storedItem.UploadedBy,

                //EncryptionSalt = null,
                StorageDirectory = storedItem.StorePath,
                //SourcedFrom = "",
                IsDeleted = false,
                IsActive = true,
                Created = DateTimeOffset.Now,
                CreatedBy = storedItem.UploadedBy,
                Modified = DateTimeOffset.Now,
                ModifiedBy = storedItem.UploadedBy
            }
        };

        var result = await _context.CRMCaseDocuments.AddAsync(crmCaseDocument);

        var countOfSavedEntities = await _context.SaveChangesAsync();

        return result.Entity;
    }

    public async Task<Document> GetDocumentById(Guid documentId)
       => await _repositoryService.GetByKeyAsync(filter: e => e.Id == documentId);
}