using System;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    [DataContract]
    public abstract class UpdateBaseMasterDataViewModel : UpdateBaseViewModel, IEquatable<UpdateBaseMasterDataViewModel>
    {
        protected UpdateBaseMasterDataViewModel()
        {
        }

        protected UpdateBaseMasterDataViewModel(Guid id, bool isActive) : base(id)
        {
            IsActive = isActive;
        }

        [DataMember(Name = "isActive")]
        public bool? IsActive { get; set; }

        public bool Equals(UpdateBaseMasterDataViewModel other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return base.Equals(other) && IsActive == other.IsActive;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                return base.GetHashCode() ^ IsActive.GetHashCode();
            }
        }
    }
}