using Atom.Web;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Ergani
{
    /// <summary>
    /// Represents a request model for a list of cards
    /// </summary>
    public class CardsRequestModel : BaseRequestModel
    {
        #region Public Properties

        /// <summary>
        /// The cards
        /// </summary>
        [JsonProperty("Card")]
        public IEnumerable<CardRequestModel>? Cards { get; set; }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public CardsRequestModel() : base()
        {

        }

        #endregion
    }
}
