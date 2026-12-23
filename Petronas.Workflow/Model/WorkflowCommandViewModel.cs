using System.Runtime.Serialization;

namespace Petronas.Workflow.Core.Model
{
    [DataContract]
    public class WorkflowCommandViewModel
    {
        [DataMember(Name = "commandName")]
        public string Name { get; set; }
        [DataMember(Name = "commandInternalName")]
        public string InternalName { get; set; }
        [DataMember(Name = "customScriptFunction")]
        public string CustomScriptFunction { get; set; }
        [DataMember(Name = "postCustomScriptFunction")]
        public string PostCustomScriptFunction { get; set; }
        [DataMember(Name = "isRemarkRequired")]
        public bool IsRemarkRequired { get; set; }

        [DataMember(Name = "commandLabelInfoFunction")]
        public string CommandLabelInfoFunction { get; set; }
        [DataMember(Name = "disableConditionFunction")]
        public string DisableConditionFunction { get; set; }
    }
}
