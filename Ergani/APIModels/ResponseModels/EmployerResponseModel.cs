using Newtonsoft.Json;
using System.Diagnostics.CodeAnalysis;

namespace Ergani
{
    /// <summary>
    /// Represents an employer
    /// </summary>
    public class EmployerResponseModel
    {
        #region Private Members

        /// <summary>
        /// The member of the <see cref="Id"/> property
        /// </summary>
        private string? mId;

        /// <summary>
        /// The member of the <see cref="VATNumber"/> property
        /// </summary>
        private string? mVATNumber;

        /// <summary>
        /// The member of the <see cref="Name"/> property
        /// </summary>
        private string? mName;

        /// <summary>
        /// The member of the <see cref="Denomination"/> property
        /// </summary>
        private string? mDenomination;

        /// <summary>
        /// The member of the <see cref="EmployerRegistrationNumber"/> property
        /// </summary>
        private string? mEmployerRegistrationNumber;

        #endregion

        #region Public Properties

        /// <summary>
        /// The Id
        /// </summary>
        [AllowNull]
        [JsonProperty("Id")]
        public string Id
        {
            get => mId ?? string.Empty;
            set => mId = value;
        }

        /// <summary>
        /// The VAT number 
        /// </summary>
        [AllowNull]
        [JsonProperty("Afm")]
        public string VATNumber
        {
            get => mVATNumber ?? string.Empty;
            set => mVATNumber = value;
        }

        /// <summary>
        /// The name 
        /// </summary>
        [AllowNull]
        [JsonProperty("Eponimia")]
        public string Name
        {
            get => mName ?? string.Empty;
            set => mName = value;
        }

        /// <summary>
        /// The denomination 
        /// </summary>
        [AllowNull]
        [JsonProperty("DiakritikosTitlos")]
        public string Denomination
        {
            get => mDenomination ?? string.Empty;
            set => mDenomination = value;
        }

        /// <summary>
        /// The employer registration number
        /// </summary>
        [AllowNull]
        [JsonProperty("Ame")]
        public string EmployerRegistrationNumber
        {
            get => mEmployerRegistrationNumber ?? string.Empty;
            set => mEmployerRegistrationNumber = value;
        }

        /// <summary>
        /// A flag indicating whether he is in the card sector
        /// </summary>
        [AllowNull]
        [JsonProperty("IsInCardSector")]
        public bool IsInCardSector { get; set; }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public EmployerResponseModel() : base()
        {

        }

        #endregion

        #region Public Methods

        /// <inheritdoc/>
        public override string ToString() => VATNumber;

        #endregion
    }
}
