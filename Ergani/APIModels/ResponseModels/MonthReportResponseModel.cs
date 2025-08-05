using Newtonsoft.Json;

namespace Ergani.APIModels.ResponseModels
{
    /// <summary>
    /// Represents a monthly report.
    /// </summary>
    public class MonthReportResponseModel
    {
        #region Public Properties

        /// <summary>
        /// The month report
        /// </summary>
        [JsonProperty("MiniaiaKatastash")]
        public InternalMonthReportResponseModel? MonthReport { get; set; }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public MonthReportResponseModel() : base()
        {

        }

        #endregion
    }
}
