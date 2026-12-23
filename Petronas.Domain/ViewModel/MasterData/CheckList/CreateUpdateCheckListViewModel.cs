using System;

namespace Petronas.Domain.ViewModel.MasterData.CheckList
{
    public class CreateUpdateCheckListViewModel
    {
        public Guid Id { get; set; }
        public string CheckList { get; set; }
        public string Description { get; set; }
        public string Type { get; set; }
        public Guid? ParentId { get; set; }
        public bool? IsActive { get; set; }

        public string ColorCode { get; set; }
        public string SapuraEnergyCategory { get; set; }
        public string VelestoCategory { get; set; }

    }
}
