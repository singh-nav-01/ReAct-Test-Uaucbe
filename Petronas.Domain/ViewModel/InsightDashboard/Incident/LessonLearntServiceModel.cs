using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    public class LessonLearntServiceModel
    {
        public string Approver { get; set; }

        public string LessonLearntNo { get; set; }

        [NotMapped]
        public string LessonLearntNumber { get; set; }

        public string BriefSummary { get; set; }

        public string Outcome { get; set; }

        public string ActiveFailure { get; set; }

        public string KeyFindings { get; set; }

        public string LessonLearnt { get; set; }

        // Attachment

        public string Image1Description { get; set; }
        public string Image2Description { get; set; }
        public string ContactPerson { get; set; }

        public string EmailAddress { get; set; }

        public string Remark { get; set; }

        public DateTime? ApprovedDate { get; set; }

        [IgnoreDataMember]
        public Guid? ApproverId { get; set; }
        public string Status { get; set; }

        //Refer to workflow on common database
    }
}
