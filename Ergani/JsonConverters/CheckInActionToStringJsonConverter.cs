using Atom.NewtonsoftJson;
using System.Collections.Generic;

namespace Ergani
{
    /// <inheritdoc/>
    public class CheckInActionToStringJsonConverter : BaseEnumToStringJsonConverter<CheckInAction>
    {

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public CheckInActionToStringJsonConverter() : base()
        {

        }

        #endregion

        #region Protected Methods

        /// <inheritdoc/>
        protected override IReadOnlyDictionary<CheckInAction, string> GetMapper() => Constants.CheckInActionToStringMapper;

        #endregion
    }
}
