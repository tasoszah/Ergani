using Newtonsoft.Json;

namespace Ergani.APIModels.ResponseModels
{
    /// <summary>
    /// Represents an EX_BASE_02 service
    /// </summary>
    public class EX_BASE_02ResponseModel
    {
        #region Public Properties

        /// <summary>
        /// The service
        /// </summary>
        [JsonProperty("EX_BASE_02")]
        public BranchResponseModel? EX_BASE_02 { get; set; }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public EX_BASE_02ResponseModel() : base()
        {

        }

        #endregion
    }
}
