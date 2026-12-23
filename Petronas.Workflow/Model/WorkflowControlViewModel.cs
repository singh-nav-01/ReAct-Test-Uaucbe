using System.Runtime.Serialization;

namespace Petronas.Workflow.Core.Model
{
    [DataContract]
    public class WorkflowControlViewModel
    {
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public string InternalName { get; set; }

    }
}
