using System;

namespace Petronas.Core.ViewModel
{
    public abstract class BaseUpdateMasterDataViewModel : BaseUpdateViewModel
    {
        protected BaseUpdateMasterDataViewModel()
        {
        }

        protected BaseUpdateMasterDataViewModel(Guid id, bool isActive) : base(id)
        {
            IsActive = isActive;
        }

        public bool? IsActive { get; set; }
    }
}