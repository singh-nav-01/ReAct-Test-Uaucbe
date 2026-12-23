using System;
using System.Collections.Generic;

namespace Petronas.Domain.ViewModel.MasterData.CompulsorySetting
{
    public class MDCompulsorySettingViewModel : MasterDataBaseViewModel
    {
        public string Name { get; set; }
        public List<string> Type { get; set; }
        public bool IsCompulsory { get; set; }
        public string LastUpdateAt { get; set; }
        public Guid? EnterpriseId { get; set; }
    }
}
