using Atom.NewtonsoftJson;
using System.Collections.Generic;

namespace Ergani
{
    /// <inheritdoc/>
    public class ServiceCodeToStringJsonConverter : BaseEnumToStringJsonConverter<ServiceCode>
    {

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public ServiceCodeToStringJsonConverter() : base()
        {

        }

        #endregion

        #region Protected Methods

        /// <inheritdoc/>
        protected override IReadOnlyDictionary<ServiceCode, string> GetMapper() => Constants.ServiceCodeToStringMapper;

        #endregion
    }
}
