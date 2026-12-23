using Petronas.Core.Common;
using Petronas.Core.Helpers;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace Petronas.Domain.Models
{
    [DataContract]
    public class BasePieChartModel<T> where T : BasePieChartItem
    {
        public BasePieChartModel()
        {
            Items = new List<T>();
        }

        [DataMember(Name = "total")]
        public int Total
        {
            get
            {
                if (Items.Any())
                    return Items.Sum(d => d.Value);

                return 0;
            }
        }

        [DataMember(Name = "items")]
        public IEnumerable<T> Items { get; set; }
    }

    [DataContract]
    public class BasePieChartItem
    {
        public bool IsMisc { get; set; }

        [DataMember(Name = "name")]
        public string Name { get; set; }

        [DataMember(Name = "y")]
        public int Value { get; set; }

        private string _color;
        [DataMember(Name = "color")]
        public string Color
        {
            get
            {
                if (_color == null)
                {
                    if (Name == Constant.UAUCInsight.SWACategory.NoCategory)
                    {
                        if (IsMisc)
                            _color = Constant.UAUCInsight.SWACategoryColor.NoCategoryMisc;
                        else
                            _color = Constant.UAUCInsight.SWACategoryColor.NoCategory;
                    }
                    else
                    {
                        _color = Util.RandomColor();
                    }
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
