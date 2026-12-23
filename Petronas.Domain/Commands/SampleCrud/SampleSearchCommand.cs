using System;

namespace Petronas.Domain.Commands.SampleCrud
{
    public class SampleSearchCommand
    {
        public Guid Id { get; set; }
        public string TextBox { get; set; }
        public string RichTextArea { get; set; }
        public string DropDown { get; set; }
        public bool CheckBox { get; set; }
        public bool RadioButton { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
}
