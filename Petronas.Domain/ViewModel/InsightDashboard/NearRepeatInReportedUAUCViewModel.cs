using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    [DataContract]
    public class NearRepeatInReportedUAUCViewModel
    {
        public NearRepeatInReportedUAUCViewModel()
        {
            Items = new List<NearRepeatInReportedUAUCModel>();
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
        public IEnumerable<NearRepeatInReportedUAUCModel> Items { get; set; }
    }

    [DataContract]
    public class NearRepeatInReportedUAUCModel
    {
        [DataMember(Name = "name")]
        public string Name { get; set; }

        [DataMember(Name = "y")]
        public int Value { get; set; }

        [DataMember(Name = "color")]
        public string Color { get; set; }
    }
}
