using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Domain.Models;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    [DataContract]
    public class PotentialIncidentPieChartViewModel : BasePieChartModel<PotentialIncidentPieChartModel>
    {
    }

    [DataContract]
    public class PotentialIncidentPieChartModel : BasePieChartItem
    {
        public string SubCategory { get; set; }

        [DataMember(Name = "name")]
        public new string Name
        {
            get
            {
                //if (string.IsNullOrEmpty(this.SubCategory))
                //    return Constant.UAUCInsight.PotentialIncidentSubCategory.Others;
                return this.SubCategory;
            }
        }

        private string _color;
        [DataMember(Name = "color")]
        public string Color
        {
            get
            {
                if (_color == null)
                {
                    if (Name == Constant.UAUCInsight.PotentialIncidentSubCategory.Others)
                        _color = Constant.UAUCInsight.PotentialIncidentSubCategoryColor.Others;
                    else
                        _color = Util.RandomColor();
                }

                return _color;
            }
            set
            {
                _color = value;
            }
        }
    }
}
