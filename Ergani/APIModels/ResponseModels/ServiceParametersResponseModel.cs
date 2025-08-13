using Newtonsoft.Json;
using System.Diagnostics.CodeAnalysis;

namespace Ergani
{
    /// <summary>
    /// Represents the parameters of services
    /// </summary>
    public class ServiceParametersResponseModel
    {
        #region Private Members

        /// <summary>
        /// The member of the <see cref="Name"/> property
        /// </summary>
        private string? mName;

        /// <summary>
        /// The member of the <see cref="Description"/> property
        /// </summary>
        private string? mDescription;

        #endregion

        #region Public Properties

        /// <summary>
        /// The name
        /// </summary>
        [AllowNull]
        [JsonProperty("name")]
        public string Name
        {
            get => mName ?? string.Empty;
            set => mName = value;
        }

        /// <summary>
        /// The description
        /// </summary>
        [AllowNull]
        [JsonProperty("description")]
        public string Description
        {
            get => mDescription ?? string.Empty;
            set => mDescription = value;
        }

        /// <summary>
        /// A flag indicating whether the parameter is required
        /// </summary>
        [JsonProperty("isRequired")]
        public bool IsRequired { get; set; }

        /// <summary>
        /// The type
        /// </summary>
        [JsonConverter(typeof(ParameterTypeToStringJsonConverter))]
        [JsonProperty("type")]
        public ParameterType? Type { get; set; }

        /// <summary>
        /// The maximum length of the parameter name if it is a text
        /// </summary>
        [JsonProperty("maxLength")]
        public int MaxLength { get; set; }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public ServiceParametersResponseModel() : base()
        {

        }

        #endregion

        #region Public Method

        /// <inheritdoc/>
        public override string ToString() => Name;

        #endregion
    }
}
