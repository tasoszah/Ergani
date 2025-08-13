using Newtonsoft.Json;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace Ergani
{
    /// <summary>
    /// Represents a service
    /// </summary>
    public class ServiceResponseModel
    {
        #region Private Members

        /// <summary>
        /// The member of the <see cref="Name"/> property
        /// </summary>
        private string? mName;

        /// <summary>
        /// The member of the <see cref="Description"/> property
        /// </summary>
        private string? mDescription;

        /// <summary>
        /// The member of the <see cref="Instrucions"/> property
        /// </summary>
        private string? mInstrucions;

        /// <summary>
        /// The member of the <see cref="Parameters"/> property
        /// </summary>
        private IEnumerable<ServiceParametersResponseModel>? mParameters;

        #endregion

        #region Public Properties

        /// <summary>
        /// The name
        /// </summary>
        [AllowNull]
        [JsonProperty("name")]
        public string Name
        {
            get => mName ?? string.Empty;
            set => mName = value;
        }

        /// <summary>
        /// The description
        /// </summary>
        [AllowNull]
        [JsonProperty("description")]
        public string Description
        {
            get => mDescription ?? string.Empty;
            set => mDescription = value;
        }

        /// <summary>
        /// The instructions
        /// </summary>
        [AllowNull]
        [JsonProperty("instructions")]
        public string Instrucions
        {
            get => mInstrucions ?? string.Empty;
            set => mInstrucions = value;
        }

        /// <summary>
        /// The parameters
        /// </summary>
        [AllowNull]
        [JsonProperty("parameters")]
        public IEnumerable<ServiceParametersResponseModel> Parameters
        {
            get => mParameters ?? Enumerable.Empty<ServiceParametersResponseModel>();
            set => mParameters = value;
        }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public ServiceResponseModel() : base()
        {

        }

        #endregion

        #region Public Methods

        /// <inheritdoc/>
        public override string ToString() => Name;

        #endregion
    }
}
