using Newtonsoft.Json;
using System.Diagnostics.CodeAnalysis;

namespace Ergani
{
    /// <summary>
    /// Represents information of a branch
    /// </summary>
    public class BranchResponseModel
    {
        #region Private Members

        /// <summary>
        /// The member of the <see cref="Branch"/> property
        /// </summary>
        private string? mBranch;

        /// <summary>
        /// The member of the <see cref="Address"/> property
        /// </summary>
        private string? mAddress;

        #endregion

        #region Public Properties

        /// <summary>
        /// The branch
        /// </summary>
        [AllowNull]
        [JsonProperty("Aa")]
        public string Branch
        {
            get => mBranch ?? string.Empty;
            set => mBranch = value;
        }

        /// <summary>
        /// The address
        /// </summary>
        [AllowNull]
        [JsonProperty("Address")]
        public string Address
        {
            get => mAddress ?? string.Empty;
            set => mAddress = value;
        }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public BranchResponseModel() : base()
        {

        }

        #endregion

        #region Public Methods

        /// <inheritdoc/>
        public override string ToString() => Address;

        #endregion
    }
}
