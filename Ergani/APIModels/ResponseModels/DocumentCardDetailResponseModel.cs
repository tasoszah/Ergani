using Newtonsoft.Json;
using System;
using System.Diagnostics.CodeAnalysis;

namespace Ergani
{
    /// <summary>
    /// Represents a card detail
    /// </summary>
    public class DocumentCardDetailResponseModel
    {
        #region Private Members

        /// <summary>
        /// The member of the <see cref="VATNumber"/> property
        /// </summary>
        private string? mVATNumber;

        /// <summary>
        /// The member of the <see cref="LastName"/> property
        /// </summary>
        private string? mLastName;

        /// <summary>
        /// The member of the <see cref="FirstName"/> property
        /// </summary>
        private string? mFirstName;

        /// <summary>
        /// The member of the <see cref="Reason"/> property
        /// </summary>
        private string? mReason;

        #endregion

        #region Public Properties

        /// <summary>
        /// The employee's VAT number
        /// </summary>
        [AllowNull]
        [JsonProperty("f_afm")]
        public string VATNumber
        {
            get => mVATNumber ?? string.Empty;
            set => mVATNumber = value;
        }

        /// <summary>
        /// The employee's last name
        /// </summary>
        [AllowNull]
        [JsonProperty("f_eponymo")]
        public string LastName
        {
            get => mLastName ?? string.Empty;
            set => mLastName = value;
        }

        /// <summary>
        /// The employee's first name
        /// </summary>
        [AllowNull]
        [JsonProperty("f_onoma")]
        public string FirstName
        {
            get => mFirstName ?? string.Empty;
            set => mFirstName = value;
        }

        /// <summary>
        /// The action type 
        /// </summary>
        [JsonConverter(typeof(CheckInActionToStringJsonConverter))]
        [JsonProperty("f_type")]
        public CheckInAction Action { get; set; }

        /// <summary>
        /// The reference date
        /// </summary>
        [JsonProperty("f_reference_date")]
        public DateOnly ReferenceDate { get; set; }

        /// <summary>
        /// The creation date
        /// </summary>
        [JsonProperty("f_date")]
        public DateTimeOffset Date { get; set; }

        /// <summary>
        /// Reason code to be filled in case of late submission
        /// </summary>
        [AllowNull]
        [JsonProperty("f_aitiologia")]
        public string Reason
        {
            get => mReason ?? string.Empty;
            set => mReason = value;
        }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public DocumentCardDetailResponseModel() : base()
        {

        }

        #endregion

        #region Public Methods

        /// <inheritdoc/>
        public override string ToString() => VATNumber;

        #endregion
    }
}
