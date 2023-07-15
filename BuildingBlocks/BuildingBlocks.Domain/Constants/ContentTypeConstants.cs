namespace BuildingBlocks.Domain.Constants
{
    public static class ContentTypeConstants
    {
        public const string ZIP = "application/zip";

        public static readonly Dictionary<string, string> _contentTypeToExtensionMap = new()
        {
            { "image/jpeg", ".jpeg" },
            { "image/jpg", ".jpg" },
            { "application/pdf", ".pdf" },
            { "application/msword", ".doc" },
            { "application/vnd.openxmlformats-officedocument.wordprocessingml.document", ".docx" },
            { "application/vnd.ms-excel", ".xls" },
            { "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", ".xlsx" },
            { "application/vnd.ms-powerpoint", ".ppt" },
            { "application/vnd.openxmlformats-officedocument.presentationml.presentation", ".pptx" },
            { "text/plain", ".txt" },
            { "application/json", ".json" },
            { "application/xml", ".xml" },
            { ZIP, ".zip" },
            { "application/x-rar-compressed", ".rar" },
            { "image/png", ".png" },
            { "image/gif", ".gif" },
            { "image/bmp", ".bmp" },
            { "image/svg+xml", ".svg" },
            { "audio/mpeg", ".mp3" },
            { "video/mp4", ".mp4" },
            { "video/quicktime", ".mov" },
            { "video/x-msvideo", ".avi" },
            { "video/x-flv", ".flv" },
            { "video/x-ms-wmv", ".wmv" },
            { "audio/wav", ".wav" },
            { "audio/midi", ".mid" },
            { "audio/aac", ".aac" },
            { "audio/ogg", ".ogg" },
            { "application/vnd.android.package-archive", ".apk" },
            { "application/x-msdownload", ".exe" },
            { "application/x-shockwave-flash", ".swf" },
            { "image/tiff", ".tiff" },
            { "image/webp", ".webp" },
            { "image/x-icon", ".ico" },
            // Add more mappings for other content types as needed
            };
    }
}
