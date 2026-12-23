using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;

namespace Petronas.Core.Helpers
{
    public class ImageResolverConverter : JsonConverter
    {
        private readonly IContractResolver resolver;

        public ImageResolverConverter(Type resolverType)
        {
            if (resolverType == null)
                throw new ArgumentNullException("resolverType");
            resolver = (IContractResolver)Activator.CreateInstance(resolverType);
            if (resolver == null)
                throw new ArgumentNullException(string.Format("Resolver type {0} not found", resolverType));
        }

        public override bool CanConvert(Type objectType)
        {
            throw new NotImplementedException("This contract resolver is intended to be applied directly with [JsonConverter(typeof(AlternateContractResolverConverter), typeof(SomeContractResolver))] or [JsonProperty(ItemConverterType = typeof(AlternateContractResolverConverter), ItemConverterParameters = ...)]");
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            if (objectType == typeof(byte[]) && reader.TokenType == JsonToken.String)
            {
                string value = (string)reader.Value;
                if (!string.IsNullOrEmpty(value))
                {
                    byte[] result = FileHelper.ConvertImageBase64StringToByte(value);
                    return result;
                }
            }

            return serializer.Deserialize(reader, objectType);
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            Type type = value.GetType();
            if (type == typeof(byte[]))
            {
                var byteValue = (byte[])value;
                if (byteValue != null && byteValue.Length > 0)
                {
                    string result = FileHelper.ConvertImageToBase64String((byte[])value);
                    serializer.Serialize(writer, result);
                    return;
                }
            }

            serializer.Serialize(writer, value);
        }
    }
}
