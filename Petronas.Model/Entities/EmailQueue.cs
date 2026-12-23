using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Petronas.Model.Entities
{
    [Table("EmailQueue")]
    public class EmailQueue : EntityBase
    {
        public string EmailTemplate { get; set; }
        public string ReceiverEmails { get; set; }
        public string CCEmails { get; set; }
        public string BCCEmails { get; set; }
        public string EmailTitle { get; set; }
        public string EmailContent { get; set; }
        public string Attachments { get; set; }
        public bool IsBodyHtml { get; set; }
        public int TrialCount { get; set; }
        public DateTime? SentAt { get; set; }
        public DateTime? NextRetryAt { get; set; }
    }
}