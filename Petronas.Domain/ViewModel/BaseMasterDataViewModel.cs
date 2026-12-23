using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    [DataContract]
    public abstract class BaseMasterDataViewModel : BaseViewModel
    {
        [DataMember(Name = "isActive")]
        public bool IsActive { get; set; }
    }
}
