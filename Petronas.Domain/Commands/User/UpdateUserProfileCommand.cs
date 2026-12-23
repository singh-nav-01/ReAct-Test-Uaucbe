using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Petronas.Core.Command;
using Petronas.Core.Helpers;
using System;

namespace Petronas.Domain.Commands.User
{
    public class UpdateUserProfileCommand : ICommand
    {
        public Guid Id { get; set; }
        public string CredentialSource { get; set; }
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public DateTime? LastLoginDate { get; set; }

        [JsonConverter(typeof(ImageResolverConverter), typeof(CamelCasePropertyNamesContractResolver))]
        public byte[] ThumbnailPhoto { get; set; }
    }
}
