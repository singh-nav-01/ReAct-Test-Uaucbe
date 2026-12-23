using System;

namespace Petronas.Domain.Commands
{
    public class UpdatePotentialSubCategoryCommand
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string ColorCode { get; set; }
    }
}
