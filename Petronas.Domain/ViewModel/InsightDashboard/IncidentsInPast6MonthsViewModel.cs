using System;

namespace Petronas.Domain.ViewModel
{
    public class IncidentsInPast6MonthsViewModel
    {
        public DateTime? Date { get; set; }
        public string IncidentType { get; set; }
        public string Opu { get; set; }
        public string Location { get; set; }
        public string Status { get; set; }
        public string Summary { get; set; }

        public Guid? OpuId { get; set; }
        public Guid? BuId { get; set; }
        public Guid? Bu2Id { get; set; }
    }
}
