using Newtonsoft.Json;

namespace BuildingBlocks.Domain.Models.Response
{
    public class RefreshTokenResponse
    {
        [JsonProperty("id_token")]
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
        [JsonProperty("claims")]
        public Claims? Claims { get; set; }
    }

    public partial class Claims
    {
        [JsonProperty("iss")]
        public Uri? Iss { get; set; }

        [JsonProperty("nbf")]
        public long Nbf { get; set; }

        [JsonProperty("iat")]
        public long Iat { get; set; }

        [JsonProperty("exp")]
        public long Exp { get; set; }

        [JsonProperty("aud")]
        public string[]? Aud { get; set; }

        [JsonProperty("amr")]
        public string? Amr { get; set; }

        [JsonProperty("client_id")]
        public string? ClientId { get; set; }

        [JsonProperty("sub")]
        public Guid Sub { get; set; }

        [JsonProperty("auth_time")]
        public long AuthTime { get; set; }

        [JsonProperty("idp")]
        public string? Idp { get; set; }

        [JsonProperty("email")]
        public string? Email { get; set; }

        [JsonProperty("role")]
        public string? Role { get; set; }

        [JsonProperty("jti")]
        public string? Jti { get; set; }

        [JsonProperty("active")]
        public bool Active { get; set; }

        [JsonProperty("scope")]
        public string Scope { get; set; }
    }
    #endregion


    public class ClientTokenResponse
    {
        [JsonProperty("access_token")]
        public string? AccessToken { get; set; }

        [JsonProperty("expires_in")]
        public int ExpiresIn { get; set; }

        [JsonProperty("token_type")]
        public string? TokenType { get; set; }

        [JsonProperty("scope")]
        public string? Scope { get; set; }
    }

}
