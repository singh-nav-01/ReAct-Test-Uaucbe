using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Petronas.Core.Helpers;
using System;

namespace Petronas.Domain.Commands
{
    public class UpdateZetoCommand
    {
        public Guid Id { get; set; }

        public bool IsActiveMisc { get; set; }

        public string Description { get; set; }

        public bool ImageEdited { get; set; }

        [JsonConverter(typeof(ImageResolverConverter), typeof(CamelCasePropertyNamesContractResolver))]
        public byte[] ImageAttachment { get; set; }

        public bool MiscImageEdited { get; set; }

        [JsonConverter(typeof(ImageResolverConverter), typeof(CamelCasePropertyNamesContractResolver))]
        public byte[] MiscImageAttachment { get; set; }
    }
}
