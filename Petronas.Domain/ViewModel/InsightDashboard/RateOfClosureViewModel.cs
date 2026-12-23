using Petronas.Core.Helpers;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    [DataContract]
    public class RateOfClosureViewModel
    {
        public RateOfClosureViewModel()
        {
            Labels = new List<string>();
            Items = new List<RateOfClosureModel>();
        }

        [DataMember(Name = "total")]
        public int Total { get; set; }

        [DataMember(Name = "average")]
        public double Average { get; set; }

        [DataMember(Name = "labels")]
        public List<string> Labels { get; set; }

        [DataMember(Name = "items")]
        public List<RateOfClosureModel> Items { get; set; }
    }

    [DataContract]
    public class RateOfClosureModel
    {
        public RateOfClosureModel()
        {
            Data = new List<int>();
        }

        [DataMember(Name = "name")]
        public string Name { get; set; }

        [DataMember(Name = "data")]
        public List<int> Data { get; set; }

        private string _color;
        [DataMember(Name = "color")]
        public string Color
        {
            get
            {
                if (_color == null)
                {
                    _color = Util.RandomColor();
                }

                return _color;
            }
            set
            {
                _color = value;
            }
        }

        //private int? _total;
        //[DataMember(Name = "total")]
        //public int Total
        //{
        //    get
        //    {
        //        if (_total == null)
        //        {
        //            _total = 0;
        //            if (Data.Any())
        //            {
        //                _total = Data.Sum();
        //            }
        //        }

        //        return _total.Value;
        //    }
        //}
    }
}
