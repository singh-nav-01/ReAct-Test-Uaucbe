using Petronas.Core.Common;

namespace Petronas.Domain.Commands.MyTask
{
    public class SearchMyTaskCommand : SearchCommand
    {
        public Constant.TaskType TaskType { get; set; }

        public bool Notification { get; set; }
    }
}
