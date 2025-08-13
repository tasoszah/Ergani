using Atom.Web;
using System;

namespace Ergani
{
    /// <summary>
    /// Request model used for submitting a document card detail
    /// </summary>
    public class DocumentCardDetailSubmissionRequestModel : BaseRequestModel
    {
        #region Public Properties

        /// <inheritdoc cref="CardDetailRequestModel.VATNumber"/>
        public string? VATNumber { get; set; }

        /// <inheritdoc cref="CardDetailRequestModel.LastName"/>
        public string? LastName { get; set; }

        /// <inheritdoc cref="CardDetailRequestModel.FirstName"/>
        public string? FirstName { get; set; }

        /// <inheritdoc cref="CardDetailRequestModel.Type"/>
        public string? Type { get; set; }

        /// <inheritdoc cref="CardDetailRequestModel.ReferenceDate"/>
        public DateOnly ReferenceDate { get; set; }

        /// <inheritdoc cref="CardDetailRequestModel.Date"/>
        public DateTime Date { get; set; }

        /// <inheritdoc cref="CardDetailRequestModel.Reason"/>
        public string? Reason { get; set; }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public DocumentCardDetailSubmissionRequestModel() : base()
        {

        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Creates and returns a <see cref="CardDetailRequestModel"/> from the current <see cref="DocumentCardDetailSubmissionRequestModel"/>
        /// </summary>
        /// <returns></returns>
        public CardDetailRequestModel ToRequestModel()
        {
            return new CardDetailRequestModel()
            {
                VATNumber = VATNumber,
                LastName = LastName,
                FirstName = FirstName,
                Type = Type,
                ReferenceDate = ReferenceDate,
                Date = Date,
                Reason = Reason
            };
        }

        #endregion
    }
}
