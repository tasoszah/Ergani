using Newtonsoft.Json;
using System.Diagnostics.CodeAnalysis;

namespace Ergani
{
    /// <summary>
    /// Represents a work type
    /// </summary>
    public class WorkTypeResponseModel
    {
        #region Private Members

        /// <summary>
        /// The member of the <see cref="Code"/> property
        /// </summary>
        private string? mCode;

        /// <summary>
        /// The member of the <see cref="Description"/> property
        /// </summary>
        private string? mDescription;

        /// <summary>
        /// The member of the <see cref="Extra"/> property
        /// </summary>
        private string? mExtra;

        #endregion

        #region Public Properties

        /// <summary>
        /// The code
        /// </summary>
        [AllowNull]
        [JsonProperty("Code")]
        public string Code
        {
            get => mCode ?? string.Empty;
            set => mCode = value;
        }

        /// <summary>
        /// The description
        /// </summary>
        [AllowNull]
        [JsonProperty("Description")]
        public string Description
        {
            get => mDescription ?? string.Empty;
            set => mDescription = value;
        }

        /// <summary>
        /// The extra
        /// </summary>
        [AllowNull]
        [JsonProperty("Extra")]
        public string Extra
        {
            get => mExtra ?? string.Empty;
            set => mExtra = value;
        }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public WorkTypeResponseModel() : base()
        {

        }

        #endregion

        #region Public Methods

        /// <inheritdoc/>
        public override string ToString() => Description;

        #endregion
    }
}
