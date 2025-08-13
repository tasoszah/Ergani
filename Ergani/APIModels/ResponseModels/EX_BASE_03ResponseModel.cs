using Newtonsoft.Json;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace Ergani
{
    /// <summary>
    /// Represents a EX_BASE_03 document
    /// </summary>
    public class EX_BASE_03ResponseModel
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
        [AllowNull]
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
        public EX_BASE_03ResponseModel() : base()
        {

        }

        #endregion
    }
}
