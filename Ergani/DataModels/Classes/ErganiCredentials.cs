namespace Ergani
{
    /// <summary>
    /// The credentials used for the Ergani API
    /// </summary>
    public record ErganiCredentials
    {
        #region Public Properties

        /// <summary>
        /// The username
        /// </summary>
        public string Username { get; }

        /// <summary>
        /// The password
        /// </summary>
        public string Password { get; }

        /// <summary>
        /// The user type
        /// </summary>
        public UserType UserType { get; }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public ErganiCredentials(string username, string password, UserType userType) : base()
        {
            Username = username ?? string.Empty;
            Password = password ?? string.Empty;
            UserType = userType;
        }

        #endregion
    }
}

