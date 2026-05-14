namespace AccountManagement.Domains.Auth
{
    [Table("VerificationCode", Schema = "Auth")]
    public class VerificationCode : BaseModel
    {
        [Key]
        public long VerificationCodeId { get; set; }

        [ForeignKey("AccountInfo")]
        public long AccountInfoId { get; set; }

        public AccountInfo? AccountInfo { get; set; }

        [MaxLength(5)]
        public string Code { get; set; } = string.Empty;

        public DateTime ExpiredTime { get; set; }

        public bool IsUsed { get; set; } = false;

        public string Email { get; set; } = string.Empty;
    }
}
