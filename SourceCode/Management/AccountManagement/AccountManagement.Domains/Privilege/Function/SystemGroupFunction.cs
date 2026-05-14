using System;
using System.Collections.Generic;
using System.Text;

namespace AccountManagement.Domains.Privilege.Function
{
    [Table("SystemGroupFunction", Schema = "Privilege")]
    public class SystemGroupFunction : BaseModel
    {
        public SystemGroupFunction() { SystemFunctions = new List<SystemFunction>(); }

        [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
        public long SystemGroupFunctionId { get; set; }

        public string Name { get; set; } = string.Empty;

        public int Level { get; set; }

        public string Icon { get; set; } = string.Empty;

        public virtual ICollection<SystemFunction> SystemFunctions { get; set; }
    }
}
