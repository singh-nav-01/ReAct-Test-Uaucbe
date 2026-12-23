using System;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel.Attachment
{
    [DataContract]
    public class CreateLinkToDocumentViewModel
    {
        [DataMember(Name = "documentName")]
        public string DocumentName { get; set; }

        [DataMember(Name = "documentType")]
        public string DocumentType { get; set; }

        [DataMember(Name = "url")]
        public string URL { get; set; }

        [DataMember(Name = "referenceId")]
        public Guid? ReferenceId { get; set; }
    }
}
