using Atom;
using Newtonsoft.Json;
using System;
using System.Diagnostics.CodeAnalysis;

namespace Ergani
{
    /// <summary>
    /// Represents a response model for log in operations
    /// </summary>
    public class LogInResponseModel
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

        /// <summary>
        /// The date the access token was created
        /// </summary>
        private readonly DateTimeOffset mDateCreated = DateTimeOffset.Now;

        #endregion

        #region Public Properties

        /// <summary>
        /// The access token
        /// </summary>
        [AllowNull]
        [JsonProperty("accessToken")]
        public string AccessToken
        {
            get => mAccessToken ?? string.Empty;
            set => mAccessToken = value;
        }

        /// <summary>
        /// The time until the access token expires from its creation time
        /// </summary>
        [JsonProperty("accessTokenExpired")]
        [JsonConverter(typeof(TimeSpanToIntJsonConverter))]
        public TimeSpan AccessTokenExpiresIn { get; set; }

        /// <summary>
        /// The refresh token
        /// </summary>
        [AllowNull]
        [JsonProperty("refreshToken")]
        public string RefreshToken
        {
            get => mRefreshToken ?? string.Empty;
            set => mRefreshToken = value;
        }

        /// <summary>
        /// The date and time when the refresh token expires
        /// </summary>
        [JsonProperty("refreshTokenExpired")]
        public DateTimeOffset RefreshTokenExpiresAt { get; set; }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public LogInResponseModel() : base()
        {

        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Returns a flag indicating whether the <see cref="AccessToken"/> has expired or not
        /// </summary>
        /// <returns></returns>
        public bool HasAccessTokenExpired()
        {
            return mDateCreated + AccessTokenExpiresIn < DateTimeOffset.Now;
        }

        /// <inheritdoc/>
        public override string ToString()
        {
            if (HasAccessTokenExpired())
                return "Access token has expired.";

            return $"Access token expires at: '{(mDateCreated + AccessTokenExpiresIn).LocalDateTime.ToShortDateTimeString()}'";
        }

        #endregion
    }
}
