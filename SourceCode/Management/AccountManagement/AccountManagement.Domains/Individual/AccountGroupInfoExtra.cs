using Common.Core.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AccountManagement.Domains.Individual
{
    [Table("AccountGroupInfoExtra", Schema = "Individual")]
    public class AccountGroupInfoExtra : BaseModel
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long AccountGroupInfoExtraId { get; set; }

        public string InfoExtraKey { get; set; } = String.Empty;

        public string InfoExtraValue { get; set; } = String.Empty;

        [ForeignKey("AccountGroupInfo")]
        public long AccountGroupInfoId { get; set; }

        [JsonIgnore]
        public AccountGroupInfo? AccountGroupInfo { get; set; }
    }
}
