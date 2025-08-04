using Atom.NewtonsoftJson;
using System.Collections.Generic;

namespace Ergani
{
    /// <inheritdoc/>
    public class UserTypeToStringJsonConverter : BaseEnumToStringJsonConverter<UserType>
    {

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public UserTypeToStringJsonConverter() : base()
        {

        }

        #endregion

        #region Protected Methods

        /// <inheritdoc/>
        protected override IReadOnlyDictionary<UserType, string> GetMapper() => Constants.UserTypeToStringMapper;

        #endregion
    }
}
