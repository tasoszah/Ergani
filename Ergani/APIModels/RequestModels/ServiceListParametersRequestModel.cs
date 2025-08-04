using Atom.Web;
using Newtonsoft.Json;

namespace Ergani
{
    /// <summary>
    /// Represents a request model for parameters of ServicesList endpoint
    /// </summary>
    public class ServiceListParametersRequestModel : BaseRequestModel  
    {
        #region Public Properties

        /// <summary>
        /// The name of the parameter
        /// </summary>
        [JsonProperty("name")]
        public string? Name { get; set; }

        /// <summary>
        /// The description of the parameter
        /// </summary>
        [JsonProperty("description")]
        public string? Description { get; set; }

        /// <summary>
        /// A flag that indicates whether the parameter is required
        /// </summary>
        [JsonProperty("isRequired")]
        public bool IsRequired { get; set; }

        /// <summary>
        /// The type of the parameter
        /// </summary>
        [JsonConverter(typeof(ParameterTypeToStringJsonConverter))]
        [JsonProperty("type")]
        public ParameterType? Type { get; set; }

        /// <summary>
        /// The maximum length of the parameter value if it is a string
        /// </summary>
        [JsonProperty("maxLenght")]
        public int MaxLenght { get; set; }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public ServiceListParametersRequestModel() : base()
        {

        }

        #endregion
    }
}
