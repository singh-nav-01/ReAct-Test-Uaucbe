using System;

namespace Petronas.Domain.Commands.User
{
    public class SearchUserCommand : SearchCommand
    {
        public Guid? CredentialSourceId { get; set; }
        public bool IsCheckUser { get; set; }
        public bool IsFilterCurrentOpu { get; set; }
        public bool IsSearchAll { get; set; }
        public bool IsUserHasMultipleRole { get; set; }
        public Guid? OpuId { get; set; }
    }
}
