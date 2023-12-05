using System.Text.Json.Serialization;

namespace BuildingBlocks.Domain.Models.Response
{
    public class RefreshTokenResponse
    {
        [JsonPropertyName("id_token")]
        public string? IdToken { get; set; }
    }

    #region Validation Response
    public class TokenValidationResponse
    {
        public TokenClaims? Claims { get; set; }
        public bool IsActive { get; set; }
    }

    public partial class TokenClaims
    {
        [JsonPropertyName("claims")]
        public Claims? Claims { get; set; }
    }

    public partial class Claims
    {
        [JsonPropertyName("iss")]
        public Uri? Iss { get; set; }

        [JsonPropertyName("nbf")]
        public long Nbf { get; set; }

        [JsonPropertyName("iat")]
        public long Iat { get; set; }

        [JsonPropertyName("exp")]
        public long Exp { get; set; }

        [JsonPropertyName("aud")]
        public string[]? Aud { get; set; }

        [JsonPropertyName("amr")]
        public string? Amr { get; set; }

        [JsonPropertyName("client_id")]
        public string? ClientId { get; set; }

        [JsonPropertyName("sub")]
        public Guid Sub { get; set; }

        [JsonPropertyName("auth_time")]
        public long AuthTime { get; set; }

        [JsonPropertyName("idp")]
        public string? Idp { get; set; }

        [JsonPropertyName("email")]
        public string? Email { get; set; }

        [JsonPropertyName("role")]
        public string? Role { get; set; }

        [JsonPropertyName("jti")]
        public string? Jti { get; set; }

        [JsonPropertyName("active")]
        public bool Active { get; set; }

        [JsonPropertyName("scope")]
        public string Scope { get; set; }
    }
    #endregion


    public class ClientTokenResponse
    {
        [JsonPropertyName("access_token")]
        public string? AccessToken { get; set; }

        [JsonPropertyName("expires_in")]
        public int ExpiresIn { get; set; }

        [JsonPropertyName("token_type")]
        public string? TokenType { get; set; }

        [JsonPropertyName("scope")]
        public string? Scope { get; set; }
    }

}
