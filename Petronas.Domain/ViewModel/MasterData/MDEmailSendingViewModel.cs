using System;

namespace Petronas.Domain.ViewModel.MasterData
{
    public class MDEmailSendingViewModel : MasterDataBaseViewModel
    {
        public string SendingTime { get; set; }
        public string HourPeriods { get; set; }
        public Guid MDEnterpriseId { get; set; }
    }
}
