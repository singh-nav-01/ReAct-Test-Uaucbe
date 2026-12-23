using Petronas.Core.Common;
using Petronas.Core.Helpers;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    [DataContract]
    public class PISubCategoryLineChartViewModel
    {
        public PISubCategoryLineChartViewModel()
        {
            Labels = new List<string>();
            Items = new List<PISubCategoryLineChartModel>();
        }

        [DataMember(Name = "total")]
        public int Total { get; set; }

        [DataMember(Name = "labels")]
        public List<string> Labels { get; set; }

        [DataMember(Name = "items")]
        public List<PISubCategoryLineChartModel> Items { get; set; }
    }

    [DataContract]
    public class PISubCategoryLineChartModel
    {
        public PISubCategoryLineChartModel()
        {
            Data = new List<PISubCategoryLineChartItem>();
        }

        [DataMember(Name = "name")]
        public string Name { get; set; }

        [DataMember(Name = "isShow")]
        public bool IsShow { get; set; } = true;

        [DataMember(Name = "data")]
        public List<PISubCategoryLineChartItem> Data { get; set; }

        private string _color;
        [DataMember(Name = "color")]
        public string Color
        {
            get
            {
                if (_color == null)
                {
                    switch (Name)
                    {
                        case Constant.UAUCInsight.PotentialIncidentSubCategory.Others:
                            _color = Constant.UAUCInsight.PotentialIncidentSubCategoryColor.Others;
                            break;
                        case Constant.UAUCInsight.PotentialIncidentSubCategory.SlightLOPC:
                            _color = Constant.UAUCInsight.PotentialIncidentSubCategoryColor.SlightLOPC;
                            break;
                        case Constant.UAUCInsight.PotentialIncidentSubCategory.PotentialLOPC:
                            _color = Constant.UAUCInsight.PotentialIncidentSubCategoryColor.PotentialLOPC;
                            break;
                        default:
                            _color = Util.RandomColor();
                            break;
                    }
                }

                return _color;
            }
            set
            {
                _color = value;
            }
        }

        private int? _total;
        public int Total
        {
            get
            {
                if (_total == null)
                {
                    _total = 0;
                    if (Data.Any())
                    {
                        _total = Data.Sum(d => d.Value);
                    }
                }

                return _total.Value;
            }
        }
    }

    [DataContract]
    public class PISubCategoryLineChartItem
    {
        [DataMember(Name = "y")]
        public int Value { get; set; }

        [DataMember(Name = "date")]
        public string Date { get; set; }

        [DataMember(Name = "subCategory")]
        public string SubCategory { get; set; }
    }
}
