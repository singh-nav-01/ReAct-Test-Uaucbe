using System;

namespace Petronas.Domain.ViewModel.UAUC
{
    public class ReportingViewModel
    {
        public string LocationName { get; set; }

        public int Ua { get; set; }

        public int Uc { get; set; }

        public int SafeAct { get; set; }

        public int Total { get; set; }

        public int TotalActionitem { get; set; }

        public string Reporter { get; set; }

        public string ObserverCategory { get; set; }

        public string Observation { get; set; }

        public string Classification { get; set; }

        public string Status { get; set; }

        public DateTime ObservationDate { get; set; }

        public string ChecklistName { get; set; }
    }
}
