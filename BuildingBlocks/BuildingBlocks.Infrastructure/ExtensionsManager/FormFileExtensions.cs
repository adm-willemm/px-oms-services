using BuildingBlocks.Domain.Constants;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.StaticFiles;

namespace BuildingBlocks.Infrastructure.ExtensionsManager
{
    public static class FormFileExtensions
    {
        private static FileExtensionContentTypeProvider _contentTypeProvider = new FileExtensionContentTypeProvider();
        public static string GetFileExtensionFromMimeType(this IFormFile file)
        {
            if (file.IsNotNull())
            {
                if (_contentTypeProvider.TryGetContentType(file.FileName, out var contentType))
                {
                    if (ContentTypeConstants._contentTypeToExtensionMap.TryGetValue(contentType, out var extension))
                    {
                        return extension;
                    }
                }
                return ".bin";
            }
            return string.Empty;
        }

        public static string GetContentTypeFromFilePath(this string filePath) 
        {
            if (filePath.IsNotNull())
            {
                if (_contentTypeProvider.TryGetContentType(filePath, out var contentType))
                {
                    return contentType;
                }
                return "application/octet-stream";
            }
            return string.Empty;
        }
    }
}
