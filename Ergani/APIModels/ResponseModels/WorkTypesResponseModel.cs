using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Ergani
{
    /// <summary>
    /// Represents a list of work types
    /// </summary>
    public class WorkTypesResponseModel
    {
        #region Private Members

        /// <summary>
        /// The member of the <see cref="WorkTypes"/> property
        /// </summary>
        private IEnumerable<WorkTypeResponseModel>? mWorkTypes;

        #endregion

        #region Public Properties

        /// <summary>
        /// A list of work types
        /// </summary>
        [JsonProperty("Param")]
        public IEnumerable<WorkTypeResponseModel> WorkTypes
        {
            get => mWorkTypes ?? Enumerable.Empty<WorkTypeResponseModel>();
            set => mWorkTypes = value;
        }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public WorkTypesResponseModel() : base()
        {

        }

        #endregion
    }
}
