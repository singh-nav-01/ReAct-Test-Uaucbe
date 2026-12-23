using System;
using System.Collections.Generic;

namespace Petronas.Domain.ViewModel.MasterData.CheckList
{
    public class CheckListTreeNodeViewModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; }
        public string Title { get; set; }

        public bool IsChecked { get; set; }

        public List<CheckListTreeNodeViewModel> Children { get; set; }
    }
}
