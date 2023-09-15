namespace BuildingBlocks.Domain.Constants
{
    public class ContentTypeConstants
    {
        public const string Zip = "application/zip";
        public const string Csv = "text/csv"; 

        public static readonly Dictionary<string, string> _contentTypeToExtensionMap = new()
        {
            //Currently supported files
            { "image/jpeg", ".jpeg" },
            { "image/jpg", ".jpg" },
            { "application/pdf", ".pdf" },
            { Zip, ".zip" },
            { Csv, ".csv" }, 
            { "image/png", ".png" },
            { "image/gif", ".gif" },
            { "image/svg+xml", ".svg" },

             /**
                { "audio/mpeg", ".mp3" },
                { "video/mp4", ".mp4" },
                { "video/quicktime", ".mov" },
                { "video/x-msvideo", ".avi" },
                { "video/x-flv", ".flv" },
                { "application/x-shockwave-flash", ".swf" },
                { "application/vnd.android.package-archive", ".apk" },
                { "video/x-ms-wmv", ".wmv" },
                { "audio/wav", ".wav" },
                { "audio/midi", ".mid" },
                { "audio/aac", ".aac" },
                { "audio/ogg", ".ogg" },
                { "application/vnd.openxmlformats-officedocument.presentationml.presentation", ".pptx" },
                { "application/x-rar-compressed", ".rar" },
                { "application/vnd.openxmlformats-officedocument.wordprocessingml.document", ".docx" },
                { "application/x-msdownload", ".exe" },
                { "application/vnd.ms-powerpoint", ".ppt" },
                { "application/json", ".json" },
                { "application/msword", ".doc" },
                { "application/vnd.ms-excel", ".xls" },
                { "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", ".xlsx" },
                { "application/xml", ".xml" },
                { "image/webp", ".webp" },
                { "image/x-icon", ".ico" },
                { "text/plain", ".txt" },
                { "text/csv", ".csv" }, 
                { "image/bmp", ".bmp" },
                { "image/tiff", ".tiff" },
                // Add more mappings for other content types as needed
             **/
            };
    }
}
