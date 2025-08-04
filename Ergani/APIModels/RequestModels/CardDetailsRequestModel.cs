using Atom.Web;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Ergani
{
    /// <summary>
    /// Represents a request model for card details
    /// </summary>
    public class CardDetailsRequestModel : BaseRequestModel
    {
        #region Public properties

        /// <summary>
        /// A list of card details
        /// </summary>
        [JsonProperty("CardDetails")]
        public IEnumerable<CardDetailRequestModel>? CardDetails { get; set; }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public CardDetailsRequestModel() : base()
        {

        }

        #endregion
    }
}
