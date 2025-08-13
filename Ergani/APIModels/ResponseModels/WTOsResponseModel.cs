using Newtonsoft.Json;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace Ergani
{
    /// <summary>
    /// Represents a list of WTOs
    /// </summary>
    public class WTOsResponseModel
    {
        #region Private Members

        /// <summary>
        /// The member of <see cref="mWTO"/> property
        /// </summary>
        private IEnumerable<WTOResponseModel>? mWTO;

        #endregion

        #region Public Properties

        /// <summary>
        /// The list of WTOs
        /// </summary>
        [AllowNull]
        [JsonProperty("WTO")]
        public IEnumerable<WTOResponseModel> WTO
        {
            get => mWTO ?? Enumerable.Empty<WTOResponseModel>();
            set => mWTO = value;
        }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public WTOsResponseModel() : base()
        {

        }

        #endregion
    }
}
