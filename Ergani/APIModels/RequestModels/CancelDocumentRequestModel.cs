using Atom.Web;
using Newtonsoft.Json;
using System;

namespace Ergani
{
    /// <summary>
    /// Represents a request model for canceling a document
    /// </summary>
    public class CancelDocumentRequestModel : BaseRequestModel
    {
        #region Public Properties

        /// <summary>
        /// The active submission code
        /// </summary>
        [JsonProperty("TypeOfDocument")]
        public string? TypeOfDocument { get; set; }

        /// <summary>
        /// The protocol number
        /// </summary>
        [JsonProperty("Protocol")]
        public string? ProtocolNumber { get; set; }

        /// <summary>
        /// The submission date
        /// </summary>
        [JsonProperty("SubmittedDate")]
        [JsonConverter(typeof(DateOnlyToStringJsonConverter))]
        public DateOnly SubmissionDate { get; set; }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public CancelDocumentRequestModel() : base()
        {

        }

        #endregion
    }
}
