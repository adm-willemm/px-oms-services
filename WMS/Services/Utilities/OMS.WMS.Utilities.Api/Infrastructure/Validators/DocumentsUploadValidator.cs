using BuildingBlocks.Domain.Constants;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using FluentValidation;
using OMS.WMS.Utilities.Api.DTO.Request.Document;

namespace OMS.WMS.Utilities.Api.Infrastructure.Validators
{
    public class DocumentsUploadValidator : AbstractValidator<DocumentsUploadDto>
    {
        private List<string> _validFiles = ContentTypeConstants._contentTypeToExtensionMap.Values.ToList();
        public DocumentsUploadValidator()
        {
            RuleFor(x => x.Files).NotNull().WithMessage("Please provide a File.");
            RuleFor(x => x.Files!).Must(HaveValidFileExtensions).WithMessage($"Only {_validFiles.ToCommaSeparatedList()} files are allowed.");
            RuleFor(x => x.Files!).Must(HaveValidFileSize).WithMessage("document size should be less than 5MB.");
        }
         
        private bool HaveValidFileExtensions(IFormFileCollection supportingDocuments)
        {
            if (supportingDocuments.IsNullOrEmpty())
            {
                return false;
            }
            foreach (var file in supportingDocuments)
            {
                string? fileExtension = Path.GetExtension(file.FileName)?.ToLowerInvariant();
                if (fileExtension.IsNull() || !_validFiles.Contains(fileExtension))
                {
                    return false;
                }
            }
            return true;
        }

        private bool HaveValidFileSize(IFormFileCollection supportingDocuments)
        {
            if (supportingDocuments.IsNullOrEmpty())
            {
                return false;
            }
            const int maxSizeInBytes = 5 * 1024 * 1024; // 5MB
            foreach (var file in supportingDocuments)
            {
                if (file.Length > maxSizeInBytes)
                {
                    return false;
                }
            }
            return true;
        }
    }

}
