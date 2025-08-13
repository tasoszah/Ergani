using Newtonsoft.Json;
using System.Diagnostics.CodeAnalysis;

namespace Ergani
{
    /// <summary>
    /// Represents a wrapper for the EX_BASE_01 document
    /// </summary>
    public class EX_BASE_01WrapperResponseModel
    {
        #region Private Members

        /// <summary>
        /// The member of the <see cref="EX_BASE_01"/> property
        /// </summary>
        private EX_BASE_01ResponseModel? mEX_BASE_01;

        #endregion

        #region Public Properties

        /// <summary>
        /// The service
        /// </summary>
        [AllowNull]
        [JsonProperty("EX_BASE_01")]
        public EX_BASE_01ResponseModel EX_BASE_01
        {
            get => mEX_BASE_01 ??= new();

            set => mEX_BASE_01 = value;
        }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public EX_BASE_01WrapperResponseModel() : base()
        {

        }

        #endregion
    }
}
