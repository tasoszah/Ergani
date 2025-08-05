using Newtonsoft.Json;

namespace Ergani
{
    /// <summary>
    /// Represents a list of document cards
    /// </summary>
    public class DocumentCardsResponseModel
    {
        #region Public Properties

        /// <summary>
        /// The document cards
        /// </summary>
        [JsonProperty("Cards")]
        public DocumentCardResponseModel? Cards { get; set; }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public DocumentCardsResponseModel() : base()
        {

        }

        #endregion
    }
}
