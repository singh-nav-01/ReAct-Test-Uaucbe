using System.Collections.Generic;
using System.Linq;

namespace Petronas.Domain.ViewModel
{
    public class LeiaReportSubmissionAnalysisViewModel
    {
        public LeiaTrendingOnZetoViolationViewModel ReportSubmissionAnalysis { get; set; }
        public List<TotalSubmissionByObservation> ListTotalSubmitByObservation { get; set; }
        public string TotalSubmitByObservation
        {
            get
            {
                if (ListTotalSubmitByObservation != null && ListTotalSubmitByObservation.Any())
                {
                    var stringValue = ListTotalSubmitByObservation.Select(o => o.TotalValue + " " + o.ObservationName);
                    return string.Join(" and ", ListTotalSubmitByObservation.Select(o => o.TotalValue + " " + o.ObservationName));
                }

                return null;
            }
        }

    }

    public class TotalSubmissionByObservation
    {
        public string ObservationName { get; set; }
        public int TotalValue { get; set; }
    }
}
