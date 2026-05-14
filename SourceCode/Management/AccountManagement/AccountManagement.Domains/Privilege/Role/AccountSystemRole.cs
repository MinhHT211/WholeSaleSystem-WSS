using AccountManagement.Domains.Individual;
using System.Security;

namespace AccountManagement.Domains.Privilege.Role
{
    [Table("AccountSystemRole", Schema = "Privilege")]
    public class AccountSystemRole : BaseModel
    {
        [Key]
        public long AccountSystemRoleId { get; set; }

        [ForeignKey("AccountInfo")]
        public long AccountInfoId { get; set; }

        [JsonIgnore]
        public AccountInfo? AccountInfo { get; set; }

        [ForeignKey("SystemFunction")]
        public long SystemFunctionId { get; set; }

        [JsonIgnore]
        public SystemFunction? SystemFunction { get; set; }

        [ForeignKey("Permission")]
        public int PermissionId { get; set; }

        [JsonIgnore]
        public Permission? Permission { get; set; }

        public string Role { get; set; } = string.Empty;
    }
}