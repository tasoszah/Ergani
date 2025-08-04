using Newtonsoft.Json;

namespace Ergani
{
    /// <summary>
    /// Represents a request model for card details 
    /// </summary>
    public class DetailsRequestModel
    {
        #region Public Properties

        /// <summary>
        /// The card details
        /// </summary>
        [JsonProperty("Details")]
        public CardDetailsRequestModel? Details { get; set; }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public DetailsRequestModel() : base()
        {

        }

        #endregion
    }
}
