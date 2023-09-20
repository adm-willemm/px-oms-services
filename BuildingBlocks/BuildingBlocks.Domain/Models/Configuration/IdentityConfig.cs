namespace BuildingBlocks.Domain.Models.Configuration
{
    public class IdentityConfig
    {
        public string? Issuer { get; set; } 
        public string? DiscoveryUrl { get; set; }
        public string? GrantType { get; set; }
        public string? ClientData { get; set; }
        public string? ClientId { get; set; }
        public string? ClientSecret { get; set; }
        public string? ApiScope { get; set; }
        public string? ResponseType { get; set; } 
        public bool SaveTokens { get; set; }
        public bool UseHttps { get; set; }
    }
}

