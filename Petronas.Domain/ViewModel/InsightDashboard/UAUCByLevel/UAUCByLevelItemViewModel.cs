using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    [DataContract]
    public class UAUCByLevelItemViewModel : BaseDataTableViewModel
    {
        [DataMember(Name = "endorser")]
        public string Endorser { get; set; }
    }
}
