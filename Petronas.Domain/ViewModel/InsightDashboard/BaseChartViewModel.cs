using Petronas.Core.Common;
using Petronas.Core.Helpers;
using System;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    [DataContract]
    public class BaseChartViewModel
    {
        public BaseChartViewModel()
        {
        }

        public bool IsMisc { get; set; }

        [DataMember(Name = "id")]
        public Guid Id { get; set; }

        private string _name;
        [DataMember(Name = "name")]
        public string Name
        {
            get
            {
                if (_name == null)
                {
                    _name = Constant.UAUCInsight.SWACategory.NoCategory;
                }
                return _name;
            }
            set
            {
                _name = value;
            }
        }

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
