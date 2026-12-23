using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    public class LeiaHighlightRiskActivityViewModel : LeiaTrendingOnZetoViolationViewModel
    {
        [DataMember(Name = "activityPerformedBy")]
        public string ActivityPerformedBy { get; set; }
    }
}
