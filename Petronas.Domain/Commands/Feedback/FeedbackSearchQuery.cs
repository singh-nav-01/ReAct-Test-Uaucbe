using System;
using System.Collections.Generic;

namespace Petronas.Domain.Commands.Feedback
{
    public class FeedbackSearchQuery : BasicSearchCommand
    {
        public string ReferenceNumber { get; set; }
        public List<int> Ratings { get; set; }
        public string Category { get; set; }
        public string Status { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
