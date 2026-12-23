namespace Petronas.Domain.Models
{
    public class GeneralReportPeriodModel
    {
        public int Month { get; set; }
        public int Year { get; set; }

        public string PostfixReportNumber
        {
            get { return string.Format("{0}-{1}", Year, Month.ToString("00")); }
        }
    }
}
