using Petronas.Core.ViewModel;
using System;

namespace Petronas.Domain.ViewModel.MasterData
{
    public class MDActivityViewModel : BaseGetMasterDataViewModel
    {
        public string Activity { get; set; }
        public string Description { get; set; }
        public string TypeLevel { get; set; }
        public Guid MDEnterpriseId { get; set; }

        public string Name
        {
            get { return Activity; }
        }
    }
}
