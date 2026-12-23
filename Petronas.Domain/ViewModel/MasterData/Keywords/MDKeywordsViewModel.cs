using System.Collections.Generic;

namespace Petronas.Domain.ViewModel.MasterData.Keywords
{
    public class MDKeywordsViewModel : MasterDataBaseViewModel
    {
        public string Name { get; set; }
        public string Type { get; set; }

        public List<MDKeywordMappingViewModel> ListKeywordMapping { get; set; } = new List<MDKeywordMappingViewModel>();
    }

    public class MDKeywordMappingViewModel : MasterDataBaseViewModel
    {
        public string Name { get; set; }
    }
}
