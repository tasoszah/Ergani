using Atom.Web;
using Newtonsoft.Json;

namespace Ergani
{
    /// <summary>
    /// Represents a request model for creating an authentication
    /// </summary>
    public class AuthenticationRequestModel : BaseRequestModel
    {
        #region Public Properties

        /// <summary>
        /// The username
        /// </summary>
        [JsonProperty("Username")]
        public string? Username { get; set; }

        /// <summary>
        /// The password
        /// </summary>
        [JsonProperty("Password")]
        public string? Password { get; set; }

        /// <summary>
        /// The user type
        /// </summary>
        [JsonProperty("UserType")]
        [JsonConverter(typeof(UserTypeToStringJsonConverter))]
        public UserType? UserType { get; set; }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public AuthenticationRequestModel() : base()
        {

        }

        #endregion
    }
}
