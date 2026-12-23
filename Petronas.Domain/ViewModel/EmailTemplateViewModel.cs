using Petronas.Core.ViewModel;

namespace Petronas.Domain.ViewModel
{
    public class EmailTemplateViewModel : BaseGetMasterDataViewModel
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string EmailSubject { get; set; }
        public string EmailBody { get; set; }
    }
}
