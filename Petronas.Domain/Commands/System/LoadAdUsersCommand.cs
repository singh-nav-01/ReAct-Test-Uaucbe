using System.Collections.Generic;

namespace Petronas.Domain.Commands.System
{
    public class LoadAdUsersCommand
    {
        public List<string> Usernames { get; set; }
    }
}