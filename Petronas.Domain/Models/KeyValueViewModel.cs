using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Petronas.Domain.Models
{
    [DataContract]
    public class KeyValueViewModel
    {
        private string _id;

        [DataMember(Name = "id")]
        public string Id
        {
            get
            {
                if (IdGuid != Guid.Empty) return IdGuid.ToString();
                return _id;
            }
            set
            {
                _id = value;
            }
        }

        [DataMember(Name = "name")]
        public string Name { get; set; }

        [DataMember(Name = "isChecked")]
        public bool IsChecked { get; set; }

        [DataMember(Name = "customFields")]
        public Dictionary<string, object> CustomFields { get; set; }

        public Guid IdGuid { get; set; }
    }
}