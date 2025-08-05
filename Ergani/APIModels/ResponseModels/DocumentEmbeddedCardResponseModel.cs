using Newtonsoft.Json;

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
        /// The member of the <see cref="Comments"/> property
        /// </summary>
        private string? mComments;

        #endregion

        #region Public Properties

        /// <summary>
        /// The employer's VAT number 
        /// </summary>
        [JsonProperty("f_afm_ergodoti")]
        public string EmployerVATNumber
        {
            get => mEmployerVATNumber ?? string.Empty;
            set => mEmployerVATNumber = value;
        }

        /// <summary>
        /// The branch
        /// </summary>
        [JsonProperty("f_aa")]
        public int Branch { get; set; }

        /// <summary>
        /// The comments
        /// </summary>
        [JsonProperty("f_comments")]
        public string Comments
        {
            get => mComments ?? string.Empty;
            set => mComments = value;
        }

        /// <summary>
        /// The details of the card
        /// </summary>
        [JsonProperty("Details")]
        public DocumentCardDetailsResponseModel? Details { get; set; }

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
