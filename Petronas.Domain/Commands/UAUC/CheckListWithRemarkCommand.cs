using System;

namespace Petronas.Domain.Commands.UAUC
{
    public class CheckListWithRemarkCommand
    {
        public Guid Id { get; set; }

        public string RemarkOthersCheckList { get; set; }
    }
}
