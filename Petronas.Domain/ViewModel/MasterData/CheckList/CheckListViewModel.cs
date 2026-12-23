using Petronas.Core.ViewModel;
using System;
using System.Collections.Generic;
using System.Web.UI.MobileControls;

namespace Petronas.Domain.ViewModel.MasterData.CheckList
{
    public class CheckListViewModel : BaseGetMasterDataViewModel
    {
        public string CheckList { get; set; }
        public string Description { get; set; }
        public string Type { get; set; }
        public string TypeLevel { get; set; }
        public Guid? ParentId { get; set; }
        public Guid MDEnterpriseId { get; set; }
        public string ParentName { get; set; }

        public string Name
        {
            get { return CheckList; }
        }
        public string ColorCode { get; set; }
        public List<string> ListSapuraCategory { get; set; }
        public string SapuraEnergyCategory { get; set; }
        public string VelestoCategory { get; set; }
        public List<VelestoModel> ListVelestoCategory { get; set; }
    }

    public class VelestoModel
    {
        public string VelestoName { get; set; }
        public List<string> ListSubVelestoCategory { get; set; }
    }

    public class VelestoParseModel
    {
        public string VelestoName { get; set; }
        public string ListSubVelestoCategory { get; set; }
    }
}
