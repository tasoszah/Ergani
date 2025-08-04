using Atom.Web;
using Newtonsoft.Json;

namespace Ergani
{
    /// <summary>
    /// Represents a request model for a card
    /// </summary>
    public class EmbeddedCardRequestModel : BaseRequestModel
    {
        #region Public Properties

        /// <summary>
        /// The VAT number of the employer
        /// </summary>
        [JsonProperty("f_afm_ergodoti")]
        public string? VATNumber { get; set; }

        /// <summary>
        /// The branch number
        /// </summary>
        [JsonProperty("f_aa")]
        public int BranchNumber { get; set; }

        /// <summary>
        /// The comments
        /// </summary>
        [JsonProperty("f_comments")]
        public string? Comments { get; set; }

        /// <summary>
        /// The details
        /// </summary>
        [JsonProperty("Details")]
        public DetailsRequestModel? Details { get; set; }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public EmbeddedCardRequestModel() : base()
        {

        }

        #endregion
    }
}
