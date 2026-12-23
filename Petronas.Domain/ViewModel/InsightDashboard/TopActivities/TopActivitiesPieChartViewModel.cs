using Petronas.Core.Common;
using Petronas.Domain.Models;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    [DataContract]
    public class TopActivitiesPieChartViewModel : BasePieChartModel<TopActivitiesPieChartItem>
    {
        [DataMember(Name = "total")]
        public new int Total { get; set; }
    }

    [DataContract]
    public class TopActivitiesPieChartItem : BasePieChartItem
    {
        public bool? IllnessInjury { get; set; }
        public bool? FireExplosion { get; set; }
        public bool? Lopc { get; set; }

        [DataMember(Name = "name")]
        public new string Name
        {
            get
            {
                if (this.IllnessInjury == true)
                    return Constant.UAUCInsight.PotentialIncidentCategory.IllnessInjury;
                if (this.FireExplosion == true)
                    return Constant.UAUCInsight.PotentialIncidentCategory.FireExplosion;
                if (this.Lopc == true)
                    return Constant.UAUCInsight.PotentialIncidentCategory.LossOfPrimaryContainmentShort;

                return "";
            }
        }

        [DataMember(Name = "color")]
        public new string Color
        {
            get
            {
                if (this.IllnessInjury == true)
                    return Constant.UAUCInsight.PotentialIncidentCategoryColor.IllnessInjury;
                if (this.FireExplosion == true)
                    return Constant.UAUCInsight.PotentialIncidentCategoryColor.FireExplosion;
                if (this.Lopc == true)
                    return Constant.UAUCInsight.PotentialIncidentCategoryColor.LossOfPrimaryContainment;

                return "";
            }
        }
    }
}
