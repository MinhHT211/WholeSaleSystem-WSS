using AccountManagement.Domains.Individual;
using System;
using System.Collections.Generic;
using System.Security;
using System.Text;

namespace AccountManagement.Domains.Privilege.Role
{
    [Table("AccountGroupSystemRole", Schema = "Privilege")]
    public class AccountGroupSystemRole : BaseModel
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long AccountGroupSystemRoleId { get; set; }

        [ForeignKey("AccountGroupInfo")]
        public long AccountGroupInfoId { get; set; }

        [JsonIgnore]
        public AccountGroupInfo? AccountGroupInfo { get; set; }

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
