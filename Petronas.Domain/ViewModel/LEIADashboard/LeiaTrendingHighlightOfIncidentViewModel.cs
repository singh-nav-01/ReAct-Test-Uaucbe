using System;
using System.Linq;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    [DataContract]
    public class LeiaTrendingHighlightOfIncidentViewModel
    {
        [DataMember(Name = "buName")]
        public string BuName { get; set; }

        [DataMember(Name = "opuName")]
        public string OpuName { get; set; }
        [DataMember(Name = "LocationName")]
        public string LocationName { get; set; }

        [DataMember(Name = "value")]
        public int Value { get; set; }

        [DataMember(Name = "startDate")]
        public string StartDate { get; set; }
        [DataMember(Name = "endDate")]
        public string EndDate { get; set; }

        [DataMember(Name = "category")]
        public string Category
        {
            get
            {
                if (!string.IsNullOrEmpty(ParentChecklistNames))
                {
                    var lstParentChecklistName = ParentChecklistNames.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries).Distinct().ToArray();
                    return string.Join(", ", lstParentChecklistName);
                }

                return null;
            }
        }

        public string ParentChecklistNames { get; set; }
    }
}
