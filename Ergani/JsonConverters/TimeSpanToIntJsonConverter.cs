using Newtonsoft.Json;
using System;

namespace Ergani
{
    /// <summary>
    /// A <see cref="JsonConverter{T}"/> used for converting a <see cref="TimeSpan"/> to an <see cref="int"/> representing the total seconds of the <see cref="TimeSpan"/> and vice versa.
    /// </summary>
    public class TimeSpanToIntJsonConverter : JsonConverter<TimeSpan>
    {
        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public TimeSpanToIntJsonConverter() : base()
        {

        }

        #endregion

        #region Public Methods

        /// <inheritdoc/>
        public override TimeSpan ReadJson(JsonReader reader, Type objectType, TimeSpan existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            var value = serializer.Deserialize<int>(reader);

            return TimeSpan.FromSeconds(value);
        }

        /// <inheritdoc/>
        public override void WriteJson(JsonWriter writer, TimeSpan value, JsonSerializer serializer)
        {
            writer.WriteValue((int)value.TotalSeconds);
        }

        #endregion
    }
}
