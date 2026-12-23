using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    [DataContract]
    public class LeiaTrendingOnZetoViolationViewModel
    {
        [DataMember(Name = "name")]
        public string Name { get; set; }

        [DataMember(Name = "value")]
        public decimal? Value { get; set; }

        [DataMember(Name = "type")]
        public string Type { get; set; }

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
        [DataMember(Name = "parentChecklistNames")]
        public string ParentChecklistNames { get; set; }

        public List<string> ListParentChecklistName { get; set; }
    }
}
