using System;

namespace AccountManagement.Domains.Auth
{
    [Table("PasswordToken", Schema = "Auth")]
    public class PasswordToken : BaseModel
    {
        [Key]
        public long PasswordTokenId { get; set; }

        [ForeignKey("AccountInfo")]
        public long AccountInfoId { get; set; }

        public AccountInfo? AccountInfo { get; set; }

        public string Token { get; set; } = String.Empty;

        public string Password { get; set; } = string.Empty;

        public DateTime ExpiredTime { get; set; } = DateTime.MinValue;
    }
}
