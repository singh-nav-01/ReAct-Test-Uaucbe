using System.ComponentModel;

namespace Petronas.Core.Common
{
    public enum WorkflowType
    {
        [Description("Workflow")]
        Workflow,
        [Description("WorkflowControl")]
        WorkflowControl,
        [Description("State")]
        State,
        [Description("StateCommand")]
        StateCommand,
        [Description("StateControl")]
        StateControl,
        [Description("StateEmail")]
        StateEmail,
        [Description("StateTask")]
        StateTask
    }

    public enum WorkflowControlType
    {
        [Description("DivZone")]
        DivZone,
        [Description("TextBox")]
        TextBox,
        [Description("TextArea")]
        TextArea,
        [Description("RichTextField")]
        RichTextField,
        [Description("Dropdownlist")]
        Dropdownlist,
        [Description("DatePicker")]
        DatePicker,
        [Description("PeoplePicker")]
        PeoplePicker,
        [Description("RadioButton")]
        RadioButton,
        [Description("Checkbox")]
        Checkbox,
        [Description("Other")]
        Other
    }

    public enum WorkflowControlAccessMode
    {
        [Description("Enabled")]
        Enabled,
        [Description("Disabled")]
        Disabled,
        [Description("Hidden")]
        Hidden
    }

    public enum WorkflowTaskAction
    {
        [Description("None")]
        None,
        [Description("Complete All Tasks")]
        CompleteAllTasks,
        [Description("Delete All Tasks")]
        DeleteAllTasks
    }

    public enum WorkflowEmailAuthorizeType
    {
        [Description("To")]
        To,
        [Description("Cc")]
        Cc,
    }
}