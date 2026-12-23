using System;

namespace Petronas.Domain.Commands
{
    public class UpdateColorCommand
    {
        public Guid Id { get; set; }
        public string TypeName { get; set; } // Type of Enterprise or Location
        public string ColorCode { get; set; }
    }
}
