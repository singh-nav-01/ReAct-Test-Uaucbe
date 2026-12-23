using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    /// <summary>
    /// Assign user to role model
    /// </summary>
    [DataContract]
    public class AssignUserToRoleViewModel
    {
        /// <summary>
        /// User Id
        /// </summary>
        public string UserId { get; set; }

        /// <summary>
        /// Role Id
        /// </summary>
        public string RoleId { get; set; }
    }
}