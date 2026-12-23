using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Petronas.Core.Command;
using Petronas.Core.Helpers;
using System;

namespace Petronas.Domain.Commands
{
    public class UploadIncidentCommand : ICommand
    {
        public string FileName { get; set; }

        public string FileType { get; set; }

        [JsonConverter(typeof(ImageResolverConverter), typeof(CamelCasePropertyNamesContractResolver))]
        public byte[] FileBase64 { get; set; }

        public DateTime UpdatedAt { get; set; }

        public string UpdatedBy { get; set; }
    }
}
