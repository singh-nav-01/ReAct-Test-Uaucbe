using System;
using System.Collections.Generic;

namespace Petronas.Domain.ViewModel.IGA
{
    public class IgaTreeRawDto
    {
        public string Name { get; set; }
        public Guid Id { get; set; }
        public Guid? ParentId { get; set; }
        public string LevelType { get; set; }
    }

    public class IgaTreeDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public List<IgaTreeDto> Children { get; set; }
        public string LevelType { get; set; }
    }
}
