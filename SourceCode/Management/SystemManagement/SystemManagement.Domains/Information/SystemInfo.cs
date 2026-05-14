using Common.Core.Models;
using Common.Core.Utilities.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SystemManagement.Domains.EnumModels;

namespace SystemManagement.Domains.Information
{
    [Table("SystemInfo", Schema = "System")]
    public class SystemInfo : BaseModel
    {
        public SystemInfo()
        {
            SystemInfoExtras = new List<SystemInfoExtra>();
        }

        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long SystemInfoId { get; set; }

        public string Name { get; set; } = String.Empty;

        public virtual ICollection<SystemInfoExtra> SystemInfoExtras { get; set; }

        public string? GetInfoExtraByKey(eSystemInformationKey key)
        {
            var infoExtraKey = IdentityGenerator.GenerateInfoExtraIdentity(SystemInfoId, (int)key);

            var infoExtra = SystemInfoExtras.FirstOrDefault(e => e.SystemInfoExtraId == infoExtraKey);
            if (infoExtra != null)
            {
                return infoExtra.InfoExtraValue;
            }

            return null;
        }
    }
}
