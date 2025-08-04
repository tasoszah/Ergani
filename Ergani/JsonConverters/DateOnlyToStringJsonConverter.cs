using Atom.NewtonsoftJson;
using System;

namespace Ergani
{
    /// <summary>
    /// A <see cref="JsonConverter{T}"/> that converts a <see cref="DateOnly"/> to an Ergani compatible <see cref="string"/>
    /// </summary>
    public class DateOnlyToStringJsonConverter : BaseFormattableValueToStringJsonConverter<DateOnly>
    {
        #region Constants

        /// <summary>
        /// The format that is used for serializing and deserializing dates
        /// </summary>
        public const string DateFormat = "yyyyMMdd";

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public DateOnlyToStringJsonConverter() 
        {

        }

        #endregion

        #region Public Methods

        /// <inheritdoc/>
        protected override string GetFormat() => DateFormat;

        #endregion
    }

}
