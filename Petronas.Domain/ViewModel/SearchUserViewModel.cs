using System;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    [DataContract]
    public class SearchUserViewModel
    {
        /// <summary>
        /// Key word to search by name or email
        /// </summary>
        [DisplayFormat(ConvertEmptyStringToNull = false)]
        public string NameOrEmail { get; set; }

        /// <summary>
        /// Flag (true) to search advance, search multiple paramters
        /// </summary>
        public bool IsAdvanceSearch { get; set; }

        /// <summary>
        /// Search by User Id
        /// </summary>
        //[DisplayFormat(ConvertEmptyStringToNull = false)]
        public Guid? UserId { get; set; }

        [DisplayFormat(ConvertEmptyStringToNull = false)]
        public string UserName { get; set; }

        /// <summary>
        /// Search user by name
        /// </summary>
        [DisplayFormat(ConvertEmptyStringToNull = false)]
        public string Name { get; set; }

        /// <summary>
        /// Search by email
        /// </summary>
        [DisplayFormat(ConvertEmptyStringToNull = false)]
        public string Email { get; set; }

        /// <summary>
        /// Search user by Organizations
        /// </summary>
        [DisplayFormat(ConvertEmptyStringToNull = false)]
        public string Organization { get; set; }

        /// <summary>
        /// Search user by Organizations
        /// </summary>
        [DisplayFormat(ConvertEmptyStringToNull = false)]
        public string FieldIds { get; set; }

        /// <summary>
        /// Use for paging
        /// </summary>
        public int PageNumber { get; set; }

        /// <summary>
        /// Use for paging
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// RoleName
        /// </summary>
        public Guid? RoleId { get; set; }
    }
}