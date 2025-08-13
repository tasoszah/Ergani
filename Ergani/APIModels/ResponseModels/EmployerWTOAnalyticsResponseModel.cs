using Newtonsoft.Json;
using System.Diagnostics.CodeAnalysis;

namespace Ergani
{
    /// <summary>
    /// Represents WTO analytics for employers.
    /// </summary>
    public class EmployerWTOAnalyticsResponseModel
    {
        #region Private Members

        /// <summary>
        /// The member of <see cref="FType"/> property
        /// </summary>
        private string? mFType;

        /// <summary>
        /// The member of <see cref="FFrom"/> property
        /// </summary>
        private string? mFFrom;

        /// <summary>
        /// The member of <see cref="FTo"/> property
        /// </summary>
        private string? mFTo;

        #endregion

        #region Public Properties

        /// <summary>
        /// The type
        /// </summary>
        [AllowNull]
        [JsonProperty("f_type")]
        public string FType
        {
            get => mFType ?? string.Empty;
            set => mFType = value;
        }

        /// <summary>
        /// The from date
        /// </summary>
        [AllowNull]
        [JsonProperty("f_from")]
        public string FFrom
        {
            get => mFFrom ?? string.Empty;
            set => mFFrom = value;
        }

        /// <summary>
        /// The to date
        /// </summary>
        [AllowNull]
        [JsonProperty("f_to")]
        public string FTo
        {
            get => mFTo ?? string.Empty;
            set => mFTo = value;
        }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public EmployerWTOAnalyticsResponseModel() : base()
        {

        }

        #endregion
    }
}
