using Newtonsoft.Json;
using System;
using System.Globalization;

namespace ITNS.ERP.Services.Credit.ViewModels.HeyBank.DAAS.Interbank_Transfer.Create
{
    internal class DateTimeUnixMillisecondsConverter :JsonConverter
    {
        private const string DateFormat = "yyyy-MM-dd";

        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(DateTime) || objectType == typeof(DateTime?);
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null || reader.Value == null)
                return null;

            return DateTime.ParseExact(reader.Value.ToString(), DateFormat, CultureInfo.InvariantCulture);
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (value is DateTime dateTime)
            {
                writer.WriteValue(dateTime.ToString(DateFormat));
            }
            else
            {
                writer.WriteNull();
            }
        }
    }
}
