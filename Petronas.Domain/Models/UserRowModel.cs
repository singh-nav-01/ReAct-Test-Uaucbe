using System;

namespace Petronas.Domain.Models
{
    public class UserRowModel
    {
        public Guid Id { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }
        public string Department { get; set; }
    }
}
