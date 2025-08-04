using Atom.Web;
using Newtonsoft.Json;
using System;

namespace Ergani
{
    /// <summary>
    /// Represents the response model a card detail.
    /// </summary>
    public class CardDetailRequestModel : BaseRequestModel
    {
        #region Public Properties

        /// <summary>
        /// The VAT number of the employee
        /// </summary>
        [JsonProperty("f_afm")]
        public string? VATNumber { get; set; }

        /// <summary>
        /// The last name of the employee
        /// </summary>
        [JsonProperty("f_eponymo")]
        public string? LastName { get; set; }

        /// <summary>
        /// The first name of the employee
        /// </summary>
        [JsonProperty("f_onoma")]
        public string? FirstName { get; set; }

        /// <summary>
        /// The type
        /// </summary>
        [JsonProperty("f_type")]
        public string? Type { get; set; }

        /// <summary>
        /// the reference date for the card detail request
        /// </summary>
        [JsonProperty("f_reference_date")]
        public DateOnly ReferenceDate { get; set; }

        /// <summary>
        /// The date of the card detail request
        /// </summary>
        [JsonProperty("f_date")]
        public DateTime Date { get; set; }

        /// <summary>
        /// The reason for the card detail request
        /// </summary>
        [JsonProperty("f_aitiologia")]
        public string? Reason { get; set; }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public CardDetailRequestModel() : base()
        {

        }

        #endregion
    }
}
