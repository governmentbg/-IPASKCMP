using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;

namespace Kontrax.InfoCenter.Portal.Utils
{
    public class JSONCustomNullDateConverter : DateTimeConverterBase
    {
        private string _dateFormat;

        public JSONCustomNullDateConverter(string dateFormat)
        {
            _dateFormat = dateFormat;
        }
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(DateTime?);
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            var str = (string)reader.Value;
            if (!string.IsNullOrWhiteSpace(str))
            {
                var d = DateTime.ParseExact(str, _dateFormat, CultureInfo.InvariantCulture);
                return d;
            }
            else
                return null;
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (!string.IsNullOrWhiteSpace((string)value))
                writer.WriteValue(Convert.ToDateTime(value).ToString(_dateFormat));
            else
                writer.WriteValue("");
            writer.Flush();
        }
    }
}