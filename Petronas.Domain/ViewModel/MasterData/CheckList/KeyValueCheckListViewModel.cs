using System;
using System.Collections.Generic;

namespace Petronas.Domain.ViewModel.MasterData.CheckList
{
    public class KeyValueCheckListViewModel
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

        public bool IsChecked { get; set; }

        public Dictionary<string, object> CustomFields { get; set; }

        public Guid IdGuid { get; set; }
        public bool ParentCheckList { get; set; }
        public string RemarkOthersCheckList { get; set; }
        public string ChildCheckList { get; set; }

        public IEnumerable<KeyValueTreeNodeCheckListViewModel> Children { get; set; }
    }
}
