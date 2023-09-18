using System.ComponentModel.DataAnnotations;

namespace BuildingBlocks.Domain.Models.Request
{
    public class TokenValidationRequest
    {
        [Required]
        public string? ClientData { get; set; }
        [Required]
        public string? ClientId { get; set; }
        [Required]
        public string? Token { get; set; }
    }

    //public class RefreshTokenRequest
    //{
    //    [Required]
    //    public string? OldRefreshToken { get; set; }
    //}

    public class ClientTokenRequest
    {
        [Required]
        public string? ClientId { get; set; }

        [Required]
        public string? ClientSecret { get; set; }
    }
}
