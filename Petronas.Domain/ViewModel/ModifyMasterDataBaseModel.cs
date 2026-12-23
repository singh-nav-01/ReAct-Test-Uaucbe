using System;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    public abstract class ModifyMasterDataBaseModel
    {
        [DataMember(Name = "id")]
        public Guid Id { get; set; }

        [DataMember(Name = "name")]
        public string Name { get; set; }

        [DataMember(Name = "description")]
        public string Description { get; set; }

        [DataMember(Name = "isActive")]
        public bool? IsActive { get; set; }
    }
}
