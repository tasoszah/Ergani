using Newtonsoft.Json;

namespace Ergani.APIModels.ResponseModels
{
    /// <summary>
    /// Represents a branch
    /// </summary>
    public class BranchResponseModel
    {
        #region Public Properties

        /// <summary>
        /// The branch
        /// </summary>
        [JsonProperty("Pararthma")]
        public InternalBranchResponseModel? Branch { get; set; }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public BranchResponseModel() : base()
        {

        }

        #endregion
    }
}
