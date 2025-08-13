using Newtonsoft.Json;

namespace Ergani
{
    /// <summary>
    /// Request model that acts as a wrapper for <see cref="CardDetailsRequestModel"/>
    /// </summary>
    public class CardDetailsWrapperRequestModel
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
        public CardDetailsWrapperRequestModel() : base()
        {

        }

        #endregion
    }
}
