using System;
using System.Collections.Generic;
using System.Text;

namespace AccountManagement.Domains.Individual
{
    [Table("AccountInfo", Schema = "Individual")]
    public class AccountInfo : BaseModel
    {
        [Key]
        public long AccountInfoId { get; set; }

        [Required]
        public string AccountGUID { get; set; } = string.Empty;

        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;

        public DateTime DateOfBirth { get; set; } = DateTime.MinValue;

        public long OrganizationInfoId { get; set; }

        public virtual ICollection<AccountInfoExtra> AccountInfoExtras { get; set; } = new HashSet<AccountInfoExtra>();

        public virtual ICollection<AccountRelationship> AccountRelationships
        {
            get;
            set;
        } = new HashSet<AccountRelationship>();

        public string GetInformationValueOrDefaultByKey(eAccountInformationKey key)
        {
            foreach (var value in AccountInfoExtras)
            {
                if (value.InfoExtraKey == key.ToString())
                {
                    return value.InfoExtraValue;
                }
            }

            return string.Empty;
        }

        public void UpdateInfoExtraByKey(eAccountInformationKey key, string value)
        {
            var info = this.AccountInfoExtras.FirstOrDefault(i => i.InfoExtraKey == key.ToString());
            if (info == null)
            {
                this.AccountInfoExtras
                    .Add(
                        new AccountInfoExtra
                        {
                            AccountInfoExtraId = IdentityGenerator.GenerateInfoExtraIdentity(AccountInfoId, (int)key),
                            InfoExtraKey = key.ToString(),
                            InfoExtraValue = value,
                            AccountInfoId = this.AccountInfoId
                        });

                return;
            }

            info.InfoExtraValue = value;
        }
    }
}
