using Petronas.Core.Command;
using Petronas.Core.Common;
using System;

namespace Petronas.Domain.Commands
{
    public class GetByIdCommand : ICommand
    {
        private string _status;

        public GetByIdCommand()
        {
        }

        public GetByIdCommand(Guid id)
        {
            Id = id;
        }

        public GetByIdCommand(Guid id, string status) : this(id)
        {
            Status = status;
        }

        public Guid Id { get; set; }
        public bool IncludeInactive { get; set; }
        public byte[] FileBytes { get; set; }
        public string Status
        {
            get { return _status; }
            set
            {
                if (value != null &&
                    !value.Equals(Constant.STATUS_ALL, StringComparison.OrdinalIgnoreCase) &&
                    !value.Equals(Constant.STATUS_ACTIVE, StringComparison.OrdinalIgnoreCase) &&
                    !value.Equals(Constant.STATUS_INACTIVE, StringComparison.OrdinalIgnoreCase))
                {
                    throw new Exception($"Invalid status '{value}', expecting either '{Constant.STATUS_ALL}', '{Constant.STATUS_ACTIVE}', or '{Constant.STATUS_INACTIVE}'");
                }

                _status = value;
            }
        }
    }
}
