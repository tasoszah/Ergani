using Newtonsoft.Json;
using System.Diagnostics.CodeAnalysis;

namespace Ergani
{
    /// <summary>
    /// Represents a card
    /// </summary>
    public class DocumentEmbeddedCardResponseModel
    {
        #region Private Members

        /// <summary>
        /// The member of the <see cref="EmployerVATNumber"/> property
        /// </summary>
        private string? mEmployerVATNumber;

        /// <summary>
        /// The member of the <see cref="Branch"/> property
        /// </summary>
        private string? mBranch;

        /// <summary>
        /// The member of the <see cref="Comments"/> property
        /// </summary>
        private string? mComments;

        /// <summary>
        /// The member of the <see cref="Details"/> property
        /// </summary>
        private DocumentCardDetailsResponseModel? mDetails;

        #endregion

        #region Public Properties

        /// <summary>
        /// The employer's VAT number 
        /// </summary>
        [AllowNull]
        [JsonProperty("f_afm_ergodoti")]
        public string EmployerVATNumber
        {
            get => mEmployerVATNumber ?? string.Empty;
            set => mEmployerVATNumber = value;
        }

        /// <summary>
        /// The branch
        /// </summary>
        [AllowNull]
        [JsonProperty("f_aa")]
        public string Branch
        {
            get => mBranch ?? string.Empty;
            set => mBranch = value;
        }

        /// <summary>
        /// The comments
        /// </summary>
        [AllowNull]
        [JsonProperty("f_comments")]
        public string Comments
        {
            get => mComments ?? string.Empty;
            set => mComments = value;
        }

        /// <summary>
        /// The details of the card
        /// </summary>
        [AllowNull]
        [JsonProperty("Details")]
        public DocumentCardDetailsResponseModel Details
        {
            get => mDetails ??= new();
            set => mDetails = value;
        }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public DocumentEmbeddedCardResponseModel() : base()
        {

        }

        #endregion

        #region Public Methods

        /// <inheritdoc/>
        public override string ToString() => EmployerVATNumber;

        #endregion
    }
}
