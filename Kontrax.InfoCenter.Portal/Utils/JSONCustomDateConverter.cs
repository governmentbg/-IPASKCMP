using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;

namespace Kontrax.InfoCenter.Portal.Utils
{
    public class JSONCustomDateConverter : DateTimeConverterBase
    {
        private string _dateFormat;

        public JSONCustomDateConverter(string dateFormat)
        {
            _dateFormat = dateFormat;
        }
        public override bool CanConvert(Type objectType)
        {
            return (objectType == typeof(DateTime)) || (objectType == typeof(DateTime?));
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null)
            {
                return null;
            }

            if (reader.TokenType == JsonToken.String)
            {
                if (string.IsNullOrEmpty(reader.Value.ToString()))
                {
                    return null;
                }
                if (DateTime.TryParseExact(reader.Value.ToString(), _dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
                {
                    return date;
                }
                else
                {
                    throw new JsonSerializationException($"Invalid date format: {reader.Value}");
                }
            }

            throw new JsonSerializationException($"Unexpected token {reader.TokenType} when parsing date.");
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (value == null)
            {
                writer.WriteNull();
            }
            else
            {
                DateTime dateValue;
                if (value is DateTime?)
                {
                    dateValue = ((DateTime?)value).Value;
                }
                else
                {
                    dateValue = (DateTime)value;
                }

                writer.WriteValue(Convert.ToDateTime(dateValue).ToString(_dateFormat));
            }
            writer.Flush();
        }
    }
}