using Newtonsoft.Json;

namespace Ergani
{
    /// <summary>
    /// Represents an EX_BASE_01 service
    /// </summary>
    public class EX_BASE_01ResponseModel
    {
        #region Public Properties

        /// <summary>
        /// The service
        /// </summary>
        [JsonProperty("EX_BASE_01")]
        public EmployerResponseModel? EX_BASE_01 { get; set; }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public EX_BASE_01ResponseModel() : base()
        {

        }

        #endregion
    }
}
