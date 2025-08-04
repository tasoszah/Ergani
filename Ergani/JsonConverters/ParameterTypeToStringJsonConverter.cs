using Atom.NewtonsoftJson;
using System.Collections.Generic;

namespace Ergani
{
    /// <inheritdoc/>
    public class ParameterTypeToStringJsonConverter : BaseEnumToStringJsonConverter<ParameterType>
    {

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public ParameterTypeToStringJsonConverter() : base()
        {

        }

        #endregion

        #region Protected Methods

        /// <inheritdoc/>
        protected override IReadOnlyDictionary<ParameterType, string> GetMapper() => Constants.ParameterTypeToStringMapper;

        #endregion
    }
}
