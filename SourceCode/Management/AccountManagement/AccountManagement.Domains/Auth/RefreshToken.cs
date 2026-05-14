namespace AccountManagement.Domains.Auth
{
    [Table("RefreshToken", Schema = "Auth")]
    public class RefreshToken : BaseModel
    {
        [Key]
        public long RefreshTokenId { get; set; }

        [ForeignKey("AccountInfo")]
        public long AccountInfoId { get; set; }

        public AccountInfo? AccountInfo { get; set; }

        public string Token { get; set; } = String.Empty;

        public string HardwareInfo { get; set; } = String.Empty;

        public DateTime ExpiredTime { get; set; } = DateTime.MinValue;
    }
}
