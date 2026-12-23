using Petronas.Core.Helpers.CustomAttributes;
using System;

namespace Petronas.Domain.ViewModel
{
    public class FiveStarRatingSubmissionViewModel
    {
        [ExcelHeader("Reference No", 10)]
        public string ReferenceNumber { get; set; }
        [ExcelHeader("Comment", 30)]
        public string Comment { get; set; }
        [ExcelHeader("Rate", 20)]
        public int Rate { get; set; }
        public Guid Id { get; set; }
        public Guid? SubmitterId { get; set; }
        [ExcelHeader("Submitter", 40)]
        public string Submitter { get; set; }
        public DateTime InsertedAt { get; set; }
        [ExcelHeader("Product", 1)]
        public string ProductName { get; set; }
        [ExcelHeader("Date", 50)]
        public string SubmissionDate
        {
            get
            {
                return InsertedAt.ToString("dd MMM yyyy");

            }
        }
        public string UserEmail { get; set; }
    }
}
