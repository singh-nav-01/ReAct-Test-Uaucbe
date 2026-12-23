using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.User
{
    public class GetUserInformationByIdCommand : ICommand
    {
        public Guid Id { get; set; }

        /// <summary>
        /// Whether user photo should be included or not.
        /// </summary>
        public bool ShouldPhotoIncluded { get; set; } = true;
    }
}
