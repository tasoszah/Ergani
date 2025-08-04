using Atom.Web;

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
