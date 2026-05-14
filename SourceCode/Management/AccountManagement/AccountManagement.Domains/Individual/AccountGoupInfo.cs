using Common.Core.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AccountManagement.Domains.Individual
{
    [Table("AccountGroupInfo", Schema = "Individual")]
    public class AccountGroupInfo : BaseModel
    {
        public AccountGroupInfo()
        {
            AccountGroupInfoExtras = new HashSet<AccountGroupInfoExtra>();
            AccountRelationships = new HashSet<AccountRelationship>();
            AccountGroupSystemRoles = new HashSet<AccountGroupSystemRole>();
        }

        [Key]
        public long AccountGroupInfoId { get; set; }

        public string Code { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public int RoleId { get; set; }

        public long OrganizationInfoId { get; set; }

        public virtual ICollection<AccountGroupInfoExtra> AccountGroupInfoExtras { get; set; }

        [JsonIgnore]
        public virtual ICollection<AccountRelationship> AccountRelationships { get; set; }


        [JsonIgnore]
        public virtual ICollection<AccountGroupSystemRole> AccountGroupSystemRoles { get; set; }

        public string GetInformationValueOrDefaultByKey(eAccountGroupInformationKey key)
        {
            foreach (var value in AccountGroupInfoExtras)
            {
                if (value.InfoExtraKey == key.ToString())
                {
                    return value.InfoExtraValue;
                }
            }

            return string.Empty;
        }

        public int GetIntValueOrDefaultByKey(eAccountGroupInformationKey key)
        {
            foreach (var value in AccountGroupInfoExtras)
            {
                if (value.InfoExtraKey == key.ToString() && value.InfoExtraValue != String.Empty)
                {
                    try
                    {
                        var val = int.Parse(value.InfoExtraValue);

                        return val;
                    }
                    catch (Exception)
                    {
                        return 0;
                    }
                }
            }

            return 0;
        }
    }
}
