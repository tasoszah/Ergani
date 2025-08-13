using Atom.Web;
using Newtonsoft.Json;

namespace Ergani
{
    /// <summary>
    /// Represents a request model for a card
    /// </summary>
    public class CardRequestModel : BaseRequestModel
    {
        #region Public Properties

        /// <summary>
        /// The VAT number of the employer
        /// </summary>
        [JsonProperty("f_afm_ergodoti")]
        public string? VATNumber { get; set; }

        /// <summary>
        /// The branch 
        /// </summary>
        [JsonProperty("f_aa")]
        public string? Branch { get; set; }

        /// <summary>
        /// The comments
        /// </summary>
        [JsonProperty("f_comments")]
        public string? Comments { get; set; }

        /// <summary>
        /// The details
        /// </summary>
        [JsonProperty("Details")]
        public CardDetailsWrapperRequestModel? Details { get; set; }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public CardRequestModel() : base()
        {

        }

        #endregion
    }
}
