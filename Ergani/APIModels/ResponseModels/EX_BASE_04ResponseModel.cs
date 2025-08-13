using Newtonsoft.Json;
using System.Diagnostics.CodeAnalysis;

namespace Ergani
{
    /// <summary>
    /// Represents a monthly report.
    /// </summary>
    public class EX_BASE_04ResponseModel
    {
        #region Private Members

        /// <summary>
        /// The member of the <see cref="MonthReport"/> property
        /// </summary>
        private MonthReportResponseModel? mMonthReport;

        #endregion

        #region Public Properties

        /// <summary>
        /// The month report
        /// </summary>
        [AllowNull]
        [JsonProperty("MiniaiaKatastash")]
        public MonthReportResponseModel MonthReport
        {
            get => mMonthReport ??= new();

            set => mMonthReport = value;
        }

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
