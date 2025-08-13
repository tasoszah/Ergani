using Newtonsoft.Json;
using System;
using System.Diagnostics.CodeAnalysis;

namespace Ergani
{
    /// <summary>
    /// Represents an employer's WTO
    /// </summary>
    public class EmployerWTOResponseModel
    {
        #region Private Members

        /// <summary>
        /// The member of <see cref="VATNumber"/> property
        /// </summary>
        private string? mVATNumber;

        /// <summary>
        /// The member of <see cref="EmployerFirstName"/> property
        /// </summary>
        private string? mEmployerFirstName;

        /// <summary>
        /// The member of <see cref="EmployerLastName"/> property
        /// </summary>
        private string? mEmployerLastName;

        /// <summary>
        /// The member of <see cref="EmployerAnalytics"/> property
        /// </summary>
        private EmployerWTOAnalyticsListResponseModel? mEmployerAnalytics;

        #endregion

        #region Public Properties

        /// <summary>
        /// The VAT number
        /// </summary>
        [AllowNull]
        [JsonProperty("f_afm")]
        public string VATNumber
        {
            get => mVATNumber ?? string.Empty;
            set => mVATNumber = value;
        }

        /// <summary>
        /// The first name
        /// </summary>
        [AllowNull]
        [JsonProperty("f_onoma")]
        public string EmployerFirstName
        {
            get => mEmployerFirstName ?? string.Empty;
            set => mEmployerFirstName = value;
        }

        /// <summary>
        /// The last name
        /// </summary>
        [AllowNull]
        [JsonProperty("f_eponymo")]
        public string EmployerLastName
        {
            get => mEmployerLastName ?? string.Empty;
            set => mEmployerLastName = value;
        }

        /// <summary>
        /// The date
        /// </summary>
        [AllowNull]
        [JsonProperty("f_date")]
        public DateOnly Date { get; set; }

        /// <summary>
        /// The analytics
        /// </summary>
        [AllowNull]
        [JsonProperty("ErgazomenosAnalytics")]
        public EmployerWTOAnalyticsListResponseModel EmployerAnalytics
        {
            get => mEmployerAnalytics ?? new ();
            set => mEmployerAnalytics = value;
        }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public EmployerWTOResponseModel() : base()
        {

        }

        #endregion

        #region Public Methods

        /// <inheritdoc/>
        public override string ToString() => VATNumber;

        #endregion
    }
}
