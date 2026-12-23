using System.Collections.Generic;

namespace Petronas.Domain.ViewModel.MasterData.Keywords
{
    public class ImportMdKeywordsViewModel
    {
        public List<MDKeywordsViewModel> TemplateBatchImport { get; set; }

        public bool IsErrorSheetName { get; set; }
        public bool IsErrorColumn { get; set; }
        public bool IsValidUAUC { get; set; }
        public bool IsErrorFormat { get; set; }
        public bool IsBlankData { get; set; }
        public string FileName { get; set; }
    }
}
