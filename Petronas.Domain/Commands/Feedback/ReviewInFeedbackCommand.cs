using System;
using System.Collections.Generic;

namespace Petronas.Domain.Commands.Feedback
{
    public class ReviewInFeedbackCommand
    {
        public List<ReviewInFeedback> LstFeedback { get; set; }
    }

    public class ReviewInFeedback
    {
        public Guid Id { get; set; }
        public bool IsReview { get; set; }
    }
}
