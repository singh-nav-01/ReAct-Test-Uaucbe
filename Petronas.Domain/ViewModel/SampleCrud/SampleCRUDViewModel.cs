using Petronas.Core.Common;
using Petronas.Workflow.Model;
using System;

namespace Petronas.Domain.ViewModel.SampleCrud
{
    public class SampleCrudViewModel : BaseWorkflowViewModel
    {
        public string RefNo { get; set; }
        public string TextBox { get; set; }
        public string TextArea { get; set; }
        public string DropdownList { get; set; }
        public bool CheckBox { get; set; }
        public bool RadioButton { get; set; }

        public string Status { get; set; }

        public string RichText { get; set; }
        public Guid? PeoplePicker { get; set; }
        public DateTime? DateTimePicker { get; set; }

        public string InsertedAtDisplay
        {
            get { return InsertedAt.HasValue ? InsertedAt.Value.ToString(Constant.DateFormat) : string.Empty; }
        }
    }
}
