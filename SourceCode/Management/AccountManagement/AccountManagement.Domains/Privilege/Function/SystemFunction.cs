using System;
using System.Collections.Generic;
using System.Text;

namespace AccountManagement.Domains.Privilege.Function
{
    [Table("SystemFunction", Schema = "Privilege")]
    public class SystemFunction : BaseModel
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long SystemFunctionId { get; set; }

        [ForeignKey("SystemGroupFunction")]
        public long SystemGroupFunctionId { get; set; }

        [JsonIgnore]
        public SystemGroupFunction? SystemGroupFunction { get; set; }

        public string Name { get; set; } = string.Empty;

        public int Level { get; set; }

        public string Icon { get; set; } = string.Empty;

        public string Route { get; set; } = string.Empty;

        public bool IsInternalComplex { get; set; }
    }
}

