using Newtonsoft.Json;
using System;
using System.Globalization;

namespace ScanPay.DataModel.Model
{
    // JToken.ToObject can round fractional numbers when binding integer properties.
    // Reject those values at the JSON boundary instead of changing purchased chances.
    public sealed class WholeRaffleQuantityConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType) => objectType == typeof(int) || objectType == typeof(long);

        public override object ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType != JsonToken.Integer && reader.TokenType != JsonToken.Float)
                throw new JsonSerializationException("Raffle quantities must be whole numbers.");
            decimal value;
            try { value = Convert.ToDecimal(reader.Value, CultureInfo.InvariantCulture); }
            catch (Exception exception) when (exception is OverflowException || exception is FormatException)
            { throw new JsonSerializationException("Raffle quantity is outside the supported range.", exception); }
            if (decimal.Truncate(value) != value)
                throw new JsonSerializationException("Raffle quantities must be whole numbers.");
            try { return objectType == typeof(int) ? (object)checked((int)value) : checked((long)value); }
            catch (OverflowException exception)
            { throw new JsonSerializationException("Raffle quantity is outside the supported range.", exception); }
        }

        public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer) => writer.WriteValue(value);
    }
}
