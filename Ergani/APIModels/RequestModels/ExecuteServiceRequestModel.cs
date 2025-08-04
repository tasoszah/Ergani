using Atom.Web;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Ergani
{
    /// <summary>
    /// Represents a request model for executing a service
    /// </summary>
    public class ExecuteServiceRequestModel : BaseRequestModel
    {
        #region Public Properties

        /// <summary>
        /// The service code
        /// </summary>
        [JsonConverter(typeof(ServiceCodeToStringJsonConverter))]
        [JsonProperty("ServiceCode")]
        public ServiceCode? ServiceCode { get; set; }

        /// <summary>
        /// The parameters 
        /// </summary>
        [JsonProperty("Parameters")]
        public IEnumerable<ExecuteServicesParametersRequestModel>? Parameters { get; set; }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public ExecuteServiceRequestModel() : base()
        {

        }

        #endregion
    }
}
