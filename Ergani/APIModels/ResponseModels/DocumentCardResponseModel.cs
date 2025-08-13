using Atom;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace Ergani
{
    /// <summary>
    /// Represents a list of cards
    /// </summary>
    public class DocumentCardResponseModel
    {
        #region Private Members

        /// <summary>
        /// The member of the <see cref="Card"/> property
        /// </summary>
        private IEnumerable<DocumentEmbeddedCardResponseModel>? mCard;

        #endregion

        #region Public Properties

        /// <summary>
        /// The cards
        /// </summary>
        [AllowNull]
        [JsonProperty("Card")]
        public IEnumerable<DocumentEmbeddedCardResponseModel> Card
        {
            get => mCard ?? Enumerable.Empty<DocumentEmbeddedCardResponseModel>();
            set => mCard = value;
        }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public DocumentCardResponseModel() : base()
        {

        }

        #endregion

        #region Public Methods

        /// <inheritdoc/>
        public override string ToString()
        {
            var items = new List<string>();

            foreach (var item in Card)
            {
                var s = item.ToString();

                if (!s.IsNullOrEmpty())
                    items.Add(s);
            }

            if (items.IsNullOrEmpty())
                return "No responses";

            return string.Join(", ", items);
        }

        #endregion
    }
}
