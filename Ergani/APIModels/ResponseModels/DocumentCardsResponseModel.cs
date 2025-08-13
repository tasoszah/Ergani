using Newtonsoft.Json;
using System.Diagnostics.CodeAnalysis;

namespace Ergani
{
    /// <summary>
    /// Represents a list of document cards
    /// </summary>
    public class DocumentCardsResponseModel
    {
        #region Private Members

        /// <summary>
        /// The member of the <see cref="Cards"/> property
        /// </summary>
        private DocumentCardResponseModel? mCards;

        #endregion

        #region Public Properties

        /// <summary>
        /// The document cards
        /// </summary>
        [AllowNull]
        [JsonProperty("Cards")]
        public DocumentCardResponseModel Cards
        {
            get => mCards ??= new();

            set => mCards = value;
        }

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
