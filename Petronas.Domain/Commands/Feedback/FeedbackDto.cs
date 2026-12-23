using System;

namespace Petronas.Domain.Commands.Feedback
{
    public class FeedbackDto
    {
        public string ReferenceNumber { get; set; }
        public string Comment { get; set; }
        public string Category { get; set; }
        public int Rating { get; set; }
        public Guid Id { get; set; }
        public string Submitter { get; set; }
        public string SubmissionDate { get; set; }
        public string Status { get; set; }
    }
}
