using Atom.Web;
using Newtonsoft.Json;

namespace Ergani
{
    /// <summary>
    /// Represents a request model for parameters of ExecuteServices endpoint
    /// </summary>
    public class ExecuteServicesParametersRequestModel : BaseRequestModel
    {
        #region Public Properties

        /// <summary>
        /// The name of the parameter
        /// </summary>
        [JsonProperty("ParameterName")]
        public string? ParameterName { get; set; }

        /// <summary>
        /// The value of the parameter
        /// </summary>
        [JsonProperty("ParameterValue")]
        public string? ParameterValue { get; set; }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public ExecuteServicesParametersRequestModel() : base()
        {

        }

        #endregion
    }
}
