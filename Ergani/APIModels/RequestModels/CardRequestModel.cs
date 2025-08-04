using Atom.Web;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Ergani
{
    /// <summary>
    /// Represents a request model for a list of cards
    /// </summary>
    public class CardRequestModel : BaseRequestModel
    {
        #region Public Properties

        /// <summary>
        /// Represents a request model for cards
        /// </summary>
        [JsonProperty("Card")]
        public IEnumerable<EmbeddedCardRequestModel>? Card { get; set; }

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
