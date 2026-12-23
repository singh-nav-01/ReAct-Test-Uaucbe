using System;

namespace Petronas.Domain.ViewModel.MasterData
{
    public class IncidentViewModel
    {
        public DateTime? Date { get; set; }
        public string IncidentType { get; set; }
        public string OpuName { get; set; }
        public string Location { get; set; }
        public string Status { get; set; }
        public string Summary { get; set; }

        public Guid? OpuId { get; set; }
    }
}
