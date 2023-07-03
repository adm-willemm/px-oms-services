using BuildingBlocks.Domain;
using System.IO.Compression;

namespace BuildingBlocks.Infrastructure.Helpers
{
    public static class FileHelper
    { 
        public static void SetFileStream(string filePath)
        {
            // Compress the content stream
            var compressedStream = new MemoryStream();
            using (var gzip = new GZipStream(compressedStream, CompressionLevel.Optimal))
            {
                using (var fileStream = new FileStream(filePath, FileMode.Open))
                {
                    fileStream.CopyTo(gzip);
                }
            }

            var resultStream = new MemoryStream(compressedStream.ToArray());

            // Rewind the memory stream to the beginning
            resultStream.Seek(0, SeekOrigin.Begin);
        }

        public static void SaveToStream(DocumentUploadDto document, string filePath)
        {
            // Save the file to the specified path
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                document.File.CopyTo(stream);
            }
        }
    }
}
