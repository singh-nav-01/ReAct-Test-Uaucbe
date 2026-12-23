namespace Petronas.Domain.Commands
{
    public class SearchManHourCommand : SearchCommand
    {
        public string ReportNo { get; set; }
        public byte? Month { get; set; }
        public int? Year { get; set; }
        public string Status { get; set; }
        public string Kpi { get; set; }

        public string OpuName { get; set; }
        public string BuName { get; set; }
    }
}
