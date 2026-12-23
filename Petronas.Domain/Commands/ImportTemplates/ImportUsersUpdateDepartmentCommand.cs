using ApiMultiPartFormData.Models;
using Petronas.Core.Command;
using System.ComponentModel.DataAnnotations;

namespace Petronas.Domain.Commands
{
    public class ImportUsersUpdateDepartmentCommand : ICommand
    {
        #region Properties

        /// <summary>
        ///     Template attachment that contains user data.
        /// </summary>
        [Required]
        public HttpFile Attachment { get; set; }

        #endregion
    }
}
