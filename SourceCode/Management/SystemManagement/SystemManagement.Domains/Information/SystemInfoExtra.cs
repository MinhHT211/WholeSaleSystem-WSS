using Common.Core.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace SystemManagement.Domains.Information
{
    [Table("SystemInfoExtra", Schema = "System")]
    public class SystemInfoExtra : BaseModel
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long SystemInfoExtraId { get; set; }

        public string InfoExtraKey { get; set; } = String.Empty;

        public string InfoExtraValue { get; set; } = String.Empty;

        [ForeignKey("SystemInfo")]
        public long SystemInfoId { get; set; }

        [JsonIgnore]
        [Newtonsoft.Json.JsonIgnore]
        public SystemInfo? SystemInfo { get; set; }
    }
}
