using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Petronas.Domain.Commands.MasterData.MDTypeOfPerson
{
    public class UpdateMDTypeOfPersonCommand
    {
        public Guid Id { get; set; }
        public string TypeOfPerson { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
    }
}
