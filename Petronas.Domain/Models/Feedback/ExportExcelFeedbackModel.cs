using Petronas.Core.Helpers.CustomAttributes;
using System;

namespace Petronas.Domain.Models.Feedback
{
    public class ExportExcelFeedbackModel
    {
        public Guid Id { get; set; }
        public int RunningNumber { get; set; }

        [ExcelHeader("Reference No", 10)]
        public string ReferenceNumber { get; set; }

        [ExcelHeader("Submitter", 20)]
        public string Submitter { get; set; }

        [ExcelHeader("Submission Date", 30)]
        public string SubmissionDate { get; set; }

        [ExcelHeader("Happiness Scale", 40)]
        public int HappinessScale { get; set; }

        [ExcelHeader("Feedback Category", 50)]
        public string FeedbackCategory { get; set; }

        [ExcelHeader("Feedback", 60)]
        public string Feedback { get; set; }

        [ExcelHeader("Status", 70)]
        public string Status { get; set; }
    }
}
