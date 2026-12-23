using System;
using System.Collections.Generic;

namespace Petronas.Domain.ViewModel.Common
{
    public class KeyValueViewModel
    {
        private string _id;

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

        public string Name { get; set; }
        public string EmailUser { get; set; }


        public bool IsChecked { get; set; }

        public Dictionary<string, object> CustomFields { get; set; }

        public Guid IdGuid { get; set; }

        public IEnumerable<KeyValueViewModel> KeyValueViewModels { get; set; }

        public Guid? AdditionId { get; set; }
    }
}
