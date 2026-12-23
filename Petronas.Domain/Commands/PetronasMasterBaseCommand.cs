using Petronas.Core.Command;
using Petronas.Domain.ViewModel;
using System;

namespace Petronas.Domain.Commands
{
    public class PetronasMasterBaseCommand : ICommand
    {
        public PetronasMasterBaseCommand(ModifyMasterDataBaseModel masterData)
        {
            this.Id = masterData.Id;

            this.Name = masterData.Name;

            this.Description = masterData.Description;

            this.IsActive = true;
            if (masterData.IsActive.HasValue)
            {
                this.IsActive = masterData.IsActive.Value;
            }
        }

        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public bool IsActive { get; set; }
    }
}
