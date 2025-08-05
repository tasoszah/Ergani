using Newtonsoft.Json;

namespace Ergani.APIModels.ResponseModels
{
    /// <summary>
    /// Represents an EX_BASE_04 service
    /// </summary>
    public class EX_BASE_04ResponseModel
    {
        #region Public Properties

        /// <summary>
        /// The service
        /// </summary>
        [JsonProperty("EX_BASE_04")]
        public MonthReportResponseModel? EX_BASE_04{ get; set; }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public EX_BASE_04ResponseModel() : base()
        {

        }

        #endregion
    }
}
