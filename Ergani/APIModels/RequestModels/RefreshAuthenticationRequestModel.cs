using Newtonsoft.Json;

namespace Ergani
{
    /// <summary>
    /// Request model used for refreshing an access token
    /// </summary>
    public class RefreshAuthenticationRequestModel
    {
        #region Private Members

        /// <summary>
        /// The member of the <see cref="AccessToken"/> property
        /// </summary>
        private string? mAccessToken;

        /// <summary>
        /// The member of the <see cref="RefreshToken"/> property
        /// </summary>
        private string? mRefreshToken;

        #endregion

        #region Public Properties

        /// <summary>
        /// The access token used for authentication
        /// </summary>
        [JsonProperty("AccessToken")]
        public string AccessToken
        {
            get => mAccessToken ?? string.Empty;
            set => mAccessToken = value;
        }

        /// <summary>
        /// The refresh token used for authentication
        /// </summary>
        [JsonProperty("RefreshToken")]
        public string RefreshToken
        {
            get => mRefreshToken ?? string.Empty;
            set => mRefreshToken = value;
        }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public RefreshAuthenticationRequestModel() : base()
        {

        }

        #endregion
    }
}
