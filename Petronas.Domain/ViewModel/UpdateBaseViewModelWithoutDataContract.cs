using System;

namespace Petronas.Domain.ViewModel
{
    public abstract class UpdateBaseViewModelWithoutDataContract
    {
        protected UpdateBaseViewModelWithoutDataContract()
        {
        }

        protected UpdateBaseViewModelWithoutDataContract(Guid id, bool isActive)
        {
            Id = id;
            IsActive = isActive;
        }

        public Guid Id { get; set; }
        public bool? IsActive { get; set; }
    }
}