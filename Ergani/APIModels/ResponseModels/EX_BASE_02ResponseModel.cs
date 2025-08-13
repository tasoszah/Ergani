using Newtonsoft.Json;
using System.Diagnostics.CodeAnalysis;

namespace Ergani
{
    /// <summary>
    /// Represents a EX_BASE_02 document
    /// </summary>
    public class EX_BASE_02ResponseModel
    {
        #region Private Members

        /// <summary>
        /// The member of the <see cref="Branch"/> property
        /// </summary>
        private BranchResponseModel? mBranch;

        #endregion

        #region Public Properties

        /// <summary>
        /// The branch
        /// </summary>
        [AllowNull]
        [JsonProperty("Pararthma")]
        public BranchResponseModel Branch
        {
            get => mBranch ??= new();

            set => mBranch = value;
        }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public EX_BASE_02ResponseModel() : base()
        {

        }

        #endregion
    }
}
