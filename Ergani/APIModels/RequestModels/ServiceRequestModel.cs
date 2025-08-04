using Atom.Web;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Ergani
{
    /// <summary>
    /// Represents a request model for a service
    /// </summary>
    public class ServiceRequestModel : BaseRequestModel
    {
        #region Public Properties

        /// <summary>
        /// The name of the service
        /// </summary>
        [JsonProperty("name")]
        public string? Name { get; set; }

        /// <summary>
        /// The description of the service
        /// </summary>
        [JsonProperty("description")]
        public string? Description { get; set; }

        /// <summary>
        /// The parameters of the service
        /// </summary>
        [JsonProperty("parameters")]
        public IEnumerable<ServiceListParametersRequestModel>? Parameters { get; set; }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public ServiceRequestModel() : base()
        {

        }

        #endregion
    }
}
