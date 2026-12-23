using System.Collections.Generic;

namespace Petronas.Model.Entities.MasterData
{
    public class MDAccessRight : MdEntityBase
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public byte[] AccessBit { get; set; }

        public string Module { get; set; }

        public int Sequence { get; set; }

        public string Category { get; set; }

        public virtual ICollection<RoleAccessRightMapping> RoleAccessRightMappings { get; set; }
    }
}
