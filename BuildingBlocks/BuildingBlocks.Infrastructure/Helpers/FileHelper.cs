using BuildingBlocks.Infrastructure.ExtensionsManager;
using CsvHelper;
using Microsoft.AspNetCore.Http;
using System.Globalization;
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

        public static void SaveToStream(Domain.Models.DocumentUploadDto document, string filePath)
        {
            // Save the file to the specified path
            using var stream = new FileStream(filePath, FileMode.Create);
            if (document.IsNotNull() && document.File.IsNotNull())
            {
                document.File.CopyTo(stream);
            }
        }

        public static async Task<List<string>> SaveFiles(Guid ownerId, IFormFileCollection files, string storagePath)
        {
            var savedFileUrls = new List<string>();

            foreach (var file in files)
            {
                var uniqueFileName = $"{ownerId}_{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                var filePath = Path.Combine(storagePath, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                savedFileUrls.Add(filePath);
            }

            return savedFileUrls;
        }

        public static async Task<byte[]> CreateZipArchive(List<string> fileUrls)
        {
            using var memoryStream = new MemoryStream();
            using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
            {
                foreach (var fileUrl in fileUrls)
                {
                    var entryName = Path.GetFileName(fileUrl);
                    var entry = archive.CreateEntry(entryName);

                    using var entryStream = entry.Open();
                    using var fileStream = new FileStream(fileUrl, FileMode.Open);
                    await fileStream.CopyToAsync(entryStream);
                }
            }

            return memoryStream.ToArray();
        }

        public async static Task<byte[]> GenerateCsv<T>(List<T> data)
        {
            using var memoryStream = new MemoryStream();

            //Generate CSV report
            using var writer = new StreamWriter(memoryStream);
            using var csvWriter = new CsvWriter(writer, CultureInfo.InvariantCulture);

            csvWriter.WriteRecords(data);
            await writer.FlushAsync();
            return memoryStream.ToArray();
        }
    }
}
