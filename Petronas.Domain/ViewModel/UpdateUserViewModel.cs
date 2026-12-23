using System;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    [DataContract]
    public class UpdateUserViewModel : UpdateBaseMasterDataViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateUserViewModel" /> class.
        /// </summary>
        /// <param name="id">Id.</param>
        /// <param name="name">Name.</param>
        /// <param name="email">Email.</param>
        /// <param name="staffId">StaffId.</param>
        /// <param name="userName"></param>
        /// <param name="organization">Organization.</param>
        /// <param name="division">Division.</param>
        /// <param name="department">Department.</param>
        /// <param name="position">Position.</param>
        /// <param name="phoneOffice">PhoneOffice.</param>
        /// <param name="phoneMobile">PhoneMobile.</param>
        /// <param name="loginType"></param>
        /// <param name="isActive"></param>
        public UpdateUserViewModel(
            Guid id,
            string name,
            string email,
            string staffId,
            string userName,
            string organization,
            string loginType,
            bool? isActive)
        {
            Id = id;
            Name = name;
            Email = email;
            StaffId = staffId;
            UserName = userName;
            Organization = organization;
            LoginType = loginType;
            IsActive = isActive;

        }

        //[Required]
        [DataMember(Name = "name")]
        public string Name { get; set; }

        //[Required]
        [DataType(DataType.EmailAddress)]
        [DataMember(Name = "email")]
        public string Email { get; set; }

        //[Required]
        [DataMember(Name = "staffId")]
        public string StaffId { get; set; }

        //[Required]
        [DataMember(Name = "userName")]
        public string UserName { get; set; }

        //[Required]
        [DataMember(Name = "organization")]
        public string Organization { get; set; }

        //[Required]
        [DataMember(Name = "loginType")]
        public string LoginType { get; set; }

        [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [DataMember(Name = "password")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [DataMember(Name = "passwordConfirmation")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string PasswordConfirmation { get; set; }

        #region Operators

        public static bool operator ==(UpdateUserViewModel left, UpdateUserViewModel right)
        {
            return Equals(left, right);
        }

        public static bool operator !=(UpdateUserViewModel left, UpdateUserViewModel right)
        {
            return !Equals(left, right);
        }

        #endregion Operators

    }
}
