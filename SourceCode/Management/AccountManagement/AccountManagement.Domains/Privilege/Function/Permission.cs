using System;
using System.Collections.Generic;
using System.Security;
using System.Text;

namespace AccountManagement.Domains.Privilege.Function
{
    [Table("Permission", Schema = "Privilege")]
    public class Permission
    {
        public Permission(ePermission @enum)
        {
            PermissionId = (int)@enum;
            Name = @enum.ToString();
        }

        public Permission()
        {
        }

        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int PermissionId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = String.Empty;

        public static implicit operator Permission(ePermission @enum) => new Permission(@enum);

        public static implicit operator ePermission(Permission type) => (ePermission)type.PermissionId;

        public override string ToString() => $"{Name}";
    }
}

