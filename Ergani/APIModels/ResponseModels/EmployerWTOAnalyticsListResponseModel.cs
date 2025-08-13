using Newtonsoft.Json;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace Ergani
{
    /// <summary>
    /// Represents a list of WTO analytics
    /// </summary>
    public class EmployerWTOAnalyticsListResponseModel
    {
        #region Private Members

        /// <summary>
        /// The member of <see cref="WTOAnalytics"/> property
        /// </summary>
        private IEnumerable<EmployerWTOAnalyticsResponseModel>? mWTOAnalytics;

        #endregion

        #region Public Properties

        /// <summary>
        /// The list
        /// </summary>
        [AllowNull]
        [JsonProperty("ErgazomenosWTOAnalytics")]
        public IEnumerable<EmployerWTOAnalyticsResponseModel> WTOAnalytics
        {
            get => mWTOAnalytics ?? Enumerable.Empty<EmployerWTOAnalyticsResponseModel>();
            set => mWTOAnalytics = value;
        }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public EmployerWTOAnalyticsListResponseModel() : base()
        {

        }

        #endregion
    }
}
