using Petronas.Domain.Models;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    [DataContract]
    public class GetPendingForEndorsementByPIPieChartViewModel : BasePieChartModel<GetPendingForEndorsementByPIPieChartItem>
    {

    }

    [DataContract]
    public class GetPendingForEndorsementByPIPieChartItem : BasePieChartItem
    {
        // Extend properties go here
    }
}
