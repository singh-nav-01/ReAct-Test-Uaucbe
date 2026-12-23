using System;

namespace Petronas.Domain.Commands
{
    public class SearchIncidentCommand : SearchCommand
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string IncidentNo { get; set; }
        public string IncidentTitle { get; set; }
        public string IncidentDescription { get; set; }
        public string IncidentType { get; set; }
        public string OpuName { get; set; }
        public string Location { get; set; }
        public string Summary { get; set; }
    }
}
