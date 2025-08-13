using Newtonsoft.Json;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace Ergani
{
    /// <summary>
    /// Represents a list of card details
    /// </summary>
    public class DocumentCardDetailsResponseModel
    {
        #region Private Members

        /// <summary>
        /// The member of the <see cref="CardDetails"/> property
        /// </summary>
        private IEnumerable<DocumentCardDetailResponseModel>? mCardDetails;

        #endregion

        #region Public Properties

        /// <summary>
        /// The card details
        /// </summary>
        [AllowNull]
        [JsonProperty("CardDetails")]
        public IEnumerable<DocumentCardDetailResponseModel> CardDetails
        {
            get => mCardDetails ?? Enumerable.Empty<DocumentCardDetailResponseModel>();
            set => mCardDetails = value;
        }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public DocumentCardDetailsResponseModel() : base()
        {

        }

        #endregion
    }
}
