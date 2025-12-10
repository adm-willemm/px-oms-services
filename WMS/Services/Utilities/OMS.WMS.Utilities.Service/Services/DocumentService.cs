
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using Mapster;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Utilities.Service.Models;
using System.Data;
using System.Data.Common;

namespace OMS.WMS.Utilities.Service.Services;

public interface IDocumentService
{
    Task<CompanyDocument> InsertCompanyDocument(Guid cid, Models.DocumentStorageItem storedItem);
    Task<CRMCaseDocument> InsertCRMCaseDocument(Guid crmcid, Models.DocumentStorageItem storedItem);
    Task<JobCardDocument> InsertJobCardDocument(Guid jobcardcid, Models.DocumentStorageItem storedItem);

    Task<JobCardActivityItemResponseDocument> InsertJobCardActivityItemResponseDocument(Guid jobcardcid, Models.DocumentStorageItem storedItem);

    Task<StockTicketDocument> InsertStockTicketDocument(Guid stockticketcid, Models.DocumentStorageItem storedItem);
    Task<IEnumerable<Document>> GetDocumentsByRefNo(Guid reference);
    Task<Document> GetDocumentById(Guid documentId);
    Task<bool> UpdateCompanyDocumentReference(Guid companyId, Guid documentId, string documentReference, Guid createdBy);
    Task<VehicleFuelSlipDocument> InsertVehicleFuelSlipDocument(Guid vehiclefuelcid, Models.DocumentStorageItem storedItem);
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

        // Add Initial Document Audit or History Record
        var documentAudit = crmCaseDocument.Document.Adapt<DocumentAudit>();
        documentAudit.HistoryId = Guid.NewGuid();
        documentAudit.VersionId = 1;

        if (documentAudit.SourcedFrom == null)
            documentAudit.SourcedFrom = string.Empty;

        _context.DocumentAudits.Add(documentAudit);

        var countOfSavedEntities = await _context.SaveChangesAsync();

        return result.Entity;
    }

    public async Task<JobCardDocument> InsertJobCardDocument(Guid jobcardcid, DocumentStorageItem storedItem)
    {
        /// insert new document record
        /// create jobcard-document mapping
        if (storedItem == null)
            throw new ArgumentNullException(nameof(storedItem));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {

                /// insert new document record
                /// create jobcard-document mapping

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
                    SourcedFrom = storedItem.SourcedFrom,
                    IsDeleted = false,
                    IsActive = true,
                    Created = DateTimeOffset.Now,
                    CreatedBy = storedItem.UploadedBy,
                    Modified = DateTimeOffset.Now,
                    ModifiedBy = storedItem.UploadedBy
                };

                var document = await _context.Documents.AddAsync(newDocument);

                var jobCardDocument = new JobCardDocument
                {
                    JobCardId = jobcardcid,
                    DocumentId = newDocument.Id,
                    ReferenceNo = storedItem.ReferenceId.Value,
                };

                var result = await _context.JobCardDocuments.AddAsync(jobCardDocument);

                //Add Initial Document Audit or History Record
               var documentAudit = newDocument.Adapt<DocumentAudit>();
                documentAudit.HistoryId = Guid.NewGuid();
                documentAudit.VersionId = 1;

                if (documentAudit.SourcedFrom == null)
                    documentAudit.SourcedFrom = string.Empty;

                _context.DocumentAudits.Add(documentAudit);
                var countOfSavedEntities = await _context.SaveChangesAsync();

                await trans.CommitAsync();

                return result.Entity;
            }
            catch (Exception ex)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync();
                throw;
            }
        }
    }

    public async Task<JobCardActivityItemResponseDocument> InsertJobCardActivityItemResponseDocument(Guid jobcardActivityItemResponsecid, DocumentStorageItem storedItem)
    {
        /// insert new document record
        /// create job-card-activity-item-response-document mapping
        if (storedItem == null)
            throw new ArgumentNullException(nameof(storedItem));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {

                /// insert new document record
                /// create job-card-activity-item-response-document mapping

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

                var jobCardActivityItemResponseDocument = new JobCardActivityItemResponseDocument
                {
                    Id = Guid.NewGuid(),
                    JobCardActivityItemResponseId = jobcardActivityItemResponsecid,
                    DocumentId = newDocument.Id,
                    ReferenceNo = storedItem.ReferenceId.Value,
                    IsActive = true,
                    IsDeleted = false,
                    Created = DateTimeOffset.Now,
                    CreatedBy= storedItem.UploadedBy,
                };
                

                var result = await _context.JobCardActivityItemResponseDocuments.AddAsync(jobCardActivityItemResponseDocument);

                //Add Initial Document Audit or History Record
                var documentAudit = newDocument.Adapt<DocumentAudit>();
                documentAudit.HistoryId = Guid.NewGuid();
                documentAudit.VersionId = 1;

                if (documentAudit.SourcedFrom == null)
                    documentAudit.SourcedFrom = string.Empty;

                _context.DocumentAudits.Add(documentAudit);
                var countOfSavedEntities = await _context.SaveChangesAsync();

                await trans.CommitAsync();

                return result.Entity;
            }
            catch (Exception ex)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync();
                throw;
            }
        }
    }

    public async Task<StockTicketDocument> InsertStockTicketDocument(Guid stockticketcid, DocumentStorageItem storedItem)
    {
        /// insert new document record
        /// create stockticket-document mapping
        if (storedItem == null)
            throw new ArgumentNullException(nameof(storedItem));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {

                /// insert new document record
                /// create stockticket-document mapping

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

                var stockTicketDocument = new StockTicketDocument
                {
                    StockTicketId = stockticketcid,
                    DocumentId = newDocument.Id,
                    ReferenceNo = storedItem.ReferenceId.Value,
                    CreatedBy = storedItem.UploadedBy,
                    Created = DateTimeOffset.Now
                };

                var result = await _context.StockTicketDocuments.AddAsync(stockTicketDocument);

                //Add Initial Document Audit or History Record
                var documentAudit = newDocument.Adapt<DocumentAudit>();
                documentAudit.HistoryId = Guid.NewGuid();
                documentAudit.VersionId = 1;

                if (documentAudit.SourcedFrom == null)
                    documentAudit.SourcedFrom = string.Empty;

                _context.DocumentAudits.Add(documentAudit);
                var countOfSavedEntities = await _context.SaveChangesAsync();

                await trans.CommitAsync();

                return result.Entity;
            }
            catch (Exception ex)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync();
                throw;
            }
        }
    }

    public async Task<VehicleFuelSlipDocument> InsertVehicleFuelSlipDocument(Guid vehiclefuelcid, DocumentStorageItem storedItem)
    {
        /// insert new document record
        /// create vehicle fuel slip -document mapping
        if (storedItem == null)
            throw new ArgumentNullException(nameof(storedItem));

        using (var trans = _context.Database.BeginTransaction())
        {
            try
            {
                /// insert new document record
                /// create vehicle fuel slip -document mapping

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
                    SourcedFrom = storedItem.SourcedFrom,
                    IsDeleted = false,
                    IsActive = true,
                    Created = DateTimeOffset.Now,
                    CreatedBy = storedItem.UploadedBy,
                    Modified = DateTimeOffset.Now,
                    ModifiedBy = storedItem.UploadedBy
                };

                var document = await _context.Documents.AddAsync(newDocument);

                var vehicleFuelSlipDocument = new VehicleFuelSlipDocument
                {
                    Id = Guid.NewGuid(),
                    VehicleFuelId = vehiclefuelcid,
                    DocumentId = newDocument.Id,
                    ReferenceNo = storedItem.ReferenceId.Value,
                    Created = DateTimeOffset.Now,
                    CreatedBy = storedItem.UploadedBy,
                    IsActive = true,
                    IsDeleted = false
                };

                var result = await _context.VehicleFuelSlipDocuments.AddAsync(vehicleFuelSlipDocument);

                //Add Initial Document Audit or History Record
                var documentAudit = newDocument.Adapt<DocumentAudit>();
                documentAudit.HistoryId = Guid.NewGuid();
                documentAudit.VersionId = 1;

                if (documentAudit.SourcedFrom == null)
                    documentAudit.SourcedFrom = string.Empty;

                _context.DocumentAudits.Add(documentAudit);
                var countOfSavedEntities = await _context.SaveChangesAsync();

                await trans.CommitAsync();

                return result.Entity;
            }
            catch (Exception ex)
            {
                // Rollback transaction in case of any error
                await trans.RollbackAsync();
                throw;
            }
        }
    }
    public async Task<Document> GetDocumentById(Guid documentId)
       => await _repositoryService.GetByKeyAsync(filter: e => e.Id == documentId);

    public async Task<bool> UpdateCompanyDocumentReference(Guid companyId, Guid documentId, string documentReference, Guid createdBy)
    {

        var saveDocument = await _context.Documents.Where(a => a.Id == documentId).FirstOrDefaultAsync();

        if (saveDocument != null)
        {
            saveDocument.DocumentReference = documentReference;
            _context.Documents.Update(saveDocument);
        }


        var companyDocument = await _context.CompanyDocuments.Where(a => a.CompanyId == companyId && a.DocumentId == documentId).FirstOrDefaultAsync();


        int companyDocumentVersionId = 0;
        using (DbCommand cmd = _context.Database.GetDbConnection().CreateCommand())
        {
            cmd.CommandText = "SELECT dbo.fn_NextCompanyDocumentAuditVersionId(@companyId,@documentId)";

            SqlParameter param1 = new SqlParameter();
            param1.ParameterName = "@companyId";
            param1.SqlDbType = SqlDbType.UniqueIdentifier;
            param1.Value = companyId;

            // pass parameter to the SQL Command
            cmd.Parameters.Add(param1);

            SqlParameter param2 = new SqlParameter();
            param2.ParameterName = "@documentId";
            param2.SqlDbType = SqlDbType.UniqueIdentifier;
            param2.Value = documentId;

            // pass parameter to the SQL Command
            cmd.Parameters.Add(param2);

            await _context.Database.OpenConnectionAsync();
            companyDocumentVersionId = (int)await cmd.ExecuteScalarAsync();
            await _context.Database.CloseConnectionAsync();
        }

        int documentVersionId = 0;
        using (DbCommand cmd = _context.Database.GetDbConnection().CreateCommand())
        {
            cmd.CommandText = "SELECT dbo.fn_NextDocumentAuditVersionId(@documentId)";

            SqlParameter param1 = new SqlParameter();
            param1.ParameterName = "@documentId";
            param1.SqlDbType = SqlDbType.UniqueIdentifier;
            param1.Value = documentId;

            // pass parameter to the SQL Command
            cmd.Parameters.Add(param1);

            await _context.Database.OpenConnectionAsync();
            documentVersionId = (int)await cmd.ExecuteScalarAsync();
            await _context.Database.CloseConnectionAsync();
        }

        var documentAudit = saveDocument.Adapt<DocumentAudit>();
        documentAudit.HistoryId = Guid.NewGuid();
        documentAudit.VersionId = documentVersionId;
        documentAudit.Created = saveDocument.Created;
        documentAudit.CreatedBy = saveDocument.CreatedBy;
        documentAudit.Modified = DateTimeOffset.Now;
        documentAudit.ModifiedBy = createdBy;

        _context.DocumentAudits.Add(documentAudit);


        var companyDocumentAudit = companyDocument.Adapt<CompanyDocumentAudit>();
        companyDocumentAudit.HistoryId = Guid.NewGuid();
        companyDocumentAudit.VersionId = companyDocumentVersionId;
        companyDocumentAudit.Created = saveDocument.Created;
        companyDocumentAudit.CreatedBy = saveDocument.CreatedBy;
        companyDocumentAudit.Modified = DateTimeOffset.Now;
        companyDocumentAudit.ModifiedBy = createdBy;

        _context.CompanyDocumentAudits.Add(companyDocumentAudit);

        return await _context.SaveChangesAsync() > 0;
    }
}