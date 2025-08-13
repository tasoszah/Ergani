using Atom.Web;
using Newtonsoft.Json;
using System.Collections;

namespace Ergani
{
    /// <summary>
    /// Request model that acts a wrapper for a <see cref="CardsRequestModel"/>
    /// </summary>
    public class CardsWrapperRequestModel : BaseRequestModel
    {
        #region Public Properties

        /// <summary>
        /// Represents a request model for cards
        /// </summary>
        [JsonProperty("Cards")]
        public CardsRequestModel? Cards { get; set; }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public CardsWrapperRequestModel() : base()
        {

        }

        #endregion
    }
}
