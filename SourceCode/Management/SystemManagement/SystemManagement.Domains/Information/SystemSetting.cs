using Common.Core.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SystemManagement.Domains.Information
{
    [Table("SystemSetting", Schema = "Information")]
    public class SystemSetting : BaseModel
    {
        [Key]
        public long SystemSettingId { get; set; }

        public string ConfigKey { get; set; } = string.Empty;

        public string ConfigValue { get; set; } = string.Empty;

        public string ConfigGroup { get; set; } = string.Empty;
    }
}