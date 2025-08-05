using Newtonsoft.Json;

namespace Ergani
{
    /// <summary>
    /// Represents an EX_BASE_03 service
    /// </summary>
    internal class EX_BASE_03ResponseModel
    {
        #region Public Properties

        /// <summary>
        /// The service
        /// </summary>
        [JsonProperty("EX_BASE_03")]
        public WorkTypesResponseModel? EX_BASE_03 { get; set; }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public EX_BASE_03ResponseModel() : base()
        {

        }

        #endregion
    }
}
