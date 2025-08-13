using Atom.Web;
using System.Collections.Generic;
using System.Linq;

namespace Ergani
{
    /// <summary>
    /// Request model used for submitting a document card
    /// </summary>
    public class DocumentCardSubmissionRequestModel : BaseRequestModel
    {
        #region Public Properties

        /// <inheritdoc cref="CardRequestModel.VATNumber"/>
        public string? VATNumber { get; set; }

        /// <inheritdoc cref="CardRequestModel.Branch"/>
        public string? Branch { get; set; }

        /// <inheritdoc cref="CardRequestModel.Comments"/>
        public string? Comments { get; set; }

        /// <inheritdoc cref="CardDetailsRequestModel.CardDetails"/>
        public IEnumerable<DocumentCardDetailSubmissionRequestModel>? Details { get; set; }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public DocumentCardSubmissionRequestModel() : base()
        {

        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Creates and returns a <see cref="CardRequestModel"/> from the current <see cref="DocumentCardSubmissionRequestModel"/>
        /// </summary>
        /// <returns></returns>
        public CardRequestModel ToRequestModel()
        {
            return new CardRequestModel()
            {
                VATNumber = VATNumber,
                Branch = Branch,
                Comments = Comments,
                Details = Details is null ? null : new CardDetailsWrapperRequestModel()
                {
                    Details = new CardDetailsRequestModel()
                    {
                        CardDetails = Details.Select(x => x.ToRequestModel()).ToList()
                    }
                }
            };
        }

        #endregion
    }
}
