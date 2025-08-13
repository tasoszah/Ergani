using Newtonsoft.Json;
using System.Diagnostics.CodeAnalysis;

namespace Ergani
{
    /// <summary>
    /// Represents a wrapper for the EX_BASE_04 document
    /// </summary>
    public class EX_BASE_04WrapperResponseModel
    {
        #region Private Members

        /// <summary>
        /// The member of the <see cref="EX_BASE_04"/> property
        /// </summary>
        private EX_BASE_04ResponseModel? mEX_BASE_04;

        #endregion

        #region Public Properties

        /// <summary>
        /// The service
        /// </summary>
        [AllowNull]
        [JsonProperty("EX_BASE_04")]
        public EX_BASE_04ResponseModel EX_BASE_04
        {
            get => mEX_BASE_04 ??= new();

            set => mEX_BASE_04 = value;
        }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public EX_BASE_04WrapperResponseModel() : base()
        {

        }

        #endregion
    }
}
