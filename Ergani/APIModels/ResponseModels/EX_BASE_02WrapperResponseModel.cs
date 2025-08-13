using Newtonsoft.Json;
using System.Diagnostics.CodeAnalysis;

namespace Ergani
{
    /// <summary>
    /// Represents a wrapper for the EX_BASE_02 document
    /// </summary>
    public class EX_BASE_02WrapperResponseModel
    {
        #region Private Members

        /// <summary>
        /// The member of the <see cref="EX_BASE_02"/> property
        /// </summary>
        private EX_BASE_02ResponseModel? mEX_BASE_02;

        #endregion

        #region Public Properties

        /// <summary>
        /// The service
        /// </summary>
        [AllowNull]
        [JsonProperty("EX_BASE_02")]
        public EX_BASE_02ResponseModel EX_BASE_02
        {
            get => mEX_BASE_02 ??= new();

            set => mEX_BASE_02 = value;
        }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public EX_BASE_02WrapperResponseModel() : base()
        {

        }

        #endregion
    }
}
