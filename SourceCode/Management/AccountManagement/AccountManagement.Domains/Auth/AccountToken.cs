namespace AccountManagement.Domains.Auth
{
    public class AccountToken
    {
        public long AccountId { get; set; }

        // Alias for backwards compatibility
        public long AccountInfoId
        {
            get => AccountId;
            set => AccountId = value;
        }

        public string Username { get; set; } = string.Empty;

        public string AccessToken { get; set; } = String.Empty;

        public string RefreshToken { get; set; } = String.Empty;

        public long TokenExpiredIn { get; set; }

        public long RefreshTokenExpiredIn { get; set; }

        // New properties for Keycloak
        public int ExpiresIn
        {
            get => (int)TokenExpiredIn;
            set => TokenExpiredIn = value;
        }

        public string TokenType { get; set; } = "Bearer";

        public long SystemId { get; set; }

        public string FullName { get; set; } = string.Empty;
    }
}
