using Common.Core.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SystemManagement.Domains.Information
{
    [Table("VersionInfo", Schema = "System")]
    public class VersionInfo : BaseModel
    {
        [Key]
        public long VersionInfoId { get; set; }

        public int Major { get; set; }

        public int Minor { get; set; }

        public int Patch { get; set; }

        public string ReleaseNote { get; set; } = string.Empty;

        public DateTime ReleaseDate { get; set; }
    }
}
