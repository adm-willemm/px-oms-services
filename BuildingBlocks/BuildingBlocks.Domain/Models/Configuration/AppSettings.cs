namespace BuildingBlocks.Domain.Models.Configuration
{
    public class AppSettings
    {
        public string? WebsiteUrl { get; set; }
        public string? EmailNotificationTemplatesPath { get; set; }
        public string? ImagesPath { get; set; }

        public string? DocumentAPIUrl { get; set; }

        public bool SendNotification { get; set; } = true;
    }
}

