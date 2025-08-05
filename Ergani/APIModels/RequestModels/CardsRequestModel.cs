using Atom.Web;
using Newtonsoft.Json;

namespace Ergani
{
    /// <summary>
    /// Represents a request model for cards
    /// </summary>
    public class CardsRequestModel : BaseRequestModel
    {
        #region Public Properties

        /// <summary>
        /// Represents a request model for cards
        /// </summary>
        [JsonProperty("Cards")]
        public CardRequestModel? Cards { get; set; }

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
