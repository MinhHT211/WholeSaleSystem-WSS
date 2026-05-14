using System;
using System.Collections.Generic;
using System.Text;

namespace AccountManagement.Domains.Individual
{
    [Table("AccountInfoExtra", Schema = "Individual")]
    public class AccountInfoExtra : BaseModel
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long AccountInfoExtraId { get; set; }

        public string InfoExtraKey { get; set; } = string.Empty;

        public string InfoExtraValue { get; set; } = string.Empty;

        [ForeignKey("AccountInfo")]
        public long AccountInfoId { get; set; }

        [JsonIgnore]
        public AccountInfo? AccountInfo { get; set; }
    }
}
