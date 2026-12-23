using System;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel.MyTask
{
    [DataContract]
    public class MyTasksViewModel : BaseViewModel
    {
        /// <summary>
        /// Gets or Sets workflowName
        /// </summary>
        [DataMember(Name = "workflowName")]
        public string WorkflowName { get; set; }
        /// <summary>
        /// Gets or Sets TaskInternalName
        /// </summary>
        [DataMember(Name = "taskInternalName")]
        public string TaskInternalName { get; set; }
        /// <summary>
        /// Gets or Sets RecordId
        /// </summary>
        [DataMember(Name = "recordId")]
        public Guid RecordId { get; set; }
        /// <summary>
        /// Gets or Sets UserId
        /// </summary>
        [DataMember(Name = "userId")]
        public Guid UserId { get; set; }
        /// <summary>
        /// Gets or Sets TaskStatus
        /// </summary>
        [DataMember(Name = "taskStatus")]
        public string TaskStatus { get; set; }
        /// <summary>
        /// Gets or Sets RequireAction
        /// </summary>
        [DataMember(Name = "requireAction")]
        public string RequireAction { get; set; }

        [DataMember(Name = "url")]
        public string URL { get; set; }
        [DataMember(Name = "title")]
        public string Title { get; set; }
        [DataMember(Name = "from")]
        public string From { get; set; }
        [DataMember(Name = "fromId")]
        public Guid FromId { get; set; }
        [DataMember(Name = "recordStatus")]
        public string RecordStatus { get; set; }
        [DataMember(Name = "referenceNo")]
        public string ReferenceNo { get; set; }
        [DataMember(Name = "dateAndTime")]
        public DateTime? DateAndTime { get; set; }
        [DataMember(Name = "dueDate")]
        public DateTime? DueDate { get; set; }
    }
}
