using Newtonsoft.Json;
using System;
using System.Diagnostics.CodeAnalysis;

namespace Ergani
{
    /// <summary>
    /// Represents a document submission
    /// </summary>
    public class DocumentSubmissionResponseModel
    {
        #region Private Members

        /// <summary>
        /// The member of the <see cref="Id"/> property
        /// </summary>
        private string? mId;

        /// <summary>
        /// The member of the <see cref="Protocol"/> property 
        /// </summary>
        private string? mProtocol;

        #endregion

        #region Public Properties

        /// <summary>
        /// The identifier
        /// </summary>
        [AllowNull]
        [JsonProperty("id")]
        public string Id
        {
            get => mId ?? string.Empty;
            set => mId = value;
        }

        /// <summary>
        /// The protocol
        /// </summary>
        [AllowNull]
        [JsonProperty("protocol")]
        public string Protocol
        {
            get => mProtocol ?? string.Empty;
            set => mProtocol = value;
        }

        /// <summary>
        /// The submission date
        /// </summary>
        [AllowNull]
        [JsonProperty("submitDate")]
        public DateTimeOffset SubmitDate { get; set; }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public DocumentSubmissionResponseModel() : base()
        {

        }

        #endregion

        #region Public Methods

        /// <inheritdoc/>
        public override string ToString() => Protocol;

        #endregion
    }
}
