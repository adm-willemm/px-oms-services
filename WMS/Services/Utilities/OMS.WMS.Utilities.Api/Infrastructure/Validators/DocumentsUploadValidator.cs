using FluentValidation;
using OMS.WMS.Utilities.Api.DTO.Request.Document;

namespace OMS.WMS.Utilities.Api.Infrastructure.Validators
{
    public class DocumentsUploadValidator : AbstractValidator<DocumentsUploadDto>
    {
        public DocumentsUploadValidator()
        {
            RuleFor(x => x.Files).Must(HaveValidFileExtensions).WithMessage("Only .SVG, .PNG, .JPG, .JPEG, .GIF, .PDF files are allowed.");
            RuleFor(x => x.Files).Must(HaveValidFileSize).WithMessage("document size should be less than 5MB.");
        }

        private bool HaveValidFileExtensions(IFormFileCollection supportingDocuments)
        {
            foreach (var file in supportingDocuments)
            {
                var fileExtension = Path.GetExtension(file.FileName)?.ToLowerInvariant();
                if (fileExtension != ".svg" && fileExtension != ".png" && fileExtension != ".jpg" 
                    && fileExtension != ".jpeg" && fileExtension != ".gif" 
                    && fileExtension != ".pdf" && fileExtension != ".csv")
                {
                    return false;
                }
            }
            return true;
        }

        private bool HaveValidFileSize(IFormFileCollection supportingDocuments)
        {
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
