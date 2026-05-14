using System;
using System.Collections.Generic;
using System.Text;

namespace AccountManagement.Domains.Individual
{
    [Table("AccountRelationship", Schema = "Individual")]
    public class AccountRelationship : BaseModel
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long AccountRelationshipId { get; set; }

        [ForeignKey("AccountGroupInfo")]
        public long AccountGroupInfoId { get; set; }

        [JsonIgnore]
        public AccountGroupInfo? AccountGroupInfo { get; set; }

        [ForeignKey("AccountInfo")]
        public long AccountInfoId { get; set; }

        [JsonIgnore]
        public AccountInfo? AccountInfo { get; set; }

        public DateTime MaturityDate { get; set; } = new DateTime(2999, 12, 31);
    }
}
