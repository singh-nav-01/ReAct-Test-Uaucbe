using System;

namespace Petronas.Core.ViewModel
{
    public abstract class BaseUpdateViewModel
    {
        protected BaseUpdateViewModel()
        {

        }

        protected BaseUpdateViewModel(Guid id)
        {
            Id = id;
        }

        public Guid Id { get; set; }
    }
}