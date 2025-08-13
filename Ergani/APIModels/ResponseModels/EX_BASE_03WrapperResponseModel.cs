using Newtonsoft.Json;
using System.Diagnostics.CodeAnalysis;

namespace Ergani
{
    /// <summary>
    /// Represents a wrapper for the EX_BASE_03 document
    /// </summary>
    public class EX_BASE_03WrapperResponseModel
    {
        #region Private Members

        /// <summary>
        /// The member of the <see cref="EX_BASE_03"/> property
        /// </summary>
        private EX_BASE_03ResponseModel? mEX_BASE_03;

        #endregion

        #region Public Properties

        /// <summary>
        /// The service
        /// </summary>
        [AllowNull]
        [JsonProperty("EX_BASE_03")]
        public EX_BASE_03ResponseModel EX_BASE_03
        {
            get => mEX_BASE_03 ??= new();

            set => mEX_BASE_03 = value;
        }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public EX_BASE_03WrapperResponseModel() : base()
        {

        }

        #endregion
    }
}
