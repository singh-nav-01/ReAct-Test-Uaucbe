using Petronas.Core.ViewModel;
using Petronas.Domain.ViewModel.Common;
using System;
using System.Collections.Generic;

namespace Petronas.Domain.ViewModel
{
    public class RoleViewModel : BaseGetMasterDataViewModel
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int NumberOfUsers { get; set; }
        public List<Guid> AccessRightIds { get; set; }
        public List<KeyValueViewModel> ListAccessRight { get; set; }
    }
}
