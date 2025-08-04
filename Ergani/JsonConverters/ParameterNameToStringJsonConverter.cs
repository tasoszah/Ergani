using Atom.NewtonsoftJson;
using System.Collections.Generic;

namespace Ergani
{
    /// <inheritdoc/>
    public class ParameterNameToStringJsonConverter : BaseEnumToStringJsonConverter<ParameterName>
    {

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public ParameterNameToStringJsonConverter() : base()
        {

        }

        #endregion

        #region Protected Methods

        /// <inheritdoc/>
        protected override IReadOnlyDictionary<ParameterName, string> GetMapper() => Constants.ParameterNameToStringMapper;

        #endregion
    }
}
