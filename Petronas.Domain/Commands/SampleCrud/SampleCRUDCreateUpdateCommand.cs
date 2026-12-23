using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.SampleCrud
{
    public class SampleCrudCreateUpdateCommand : ICommand
    {
        public Guid Id { get; set; }
        public string TextBox { get; set; }
        public string TextArea { get; set; }
        public string DropdownList { get; set; }
        public bool CheckBox { get; set; }
        public bool RadioButton { get; set; }
        public Guid CommandId { get; set; }
        public string RichText { get; set; }
        public Guid? PeoplePicker { get; set; }
        public DateTime? DateTimePicker { get; set; }
    }
}
