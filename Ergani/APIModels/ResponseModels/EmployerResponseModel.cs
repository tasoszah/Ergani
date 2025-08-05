using Newtonsoft.Json;

namespace Ergani
{
    /// <summary>
    /// Represents an employer
    /// </summary>
    public class EmployerResponseModel
    {
        #region Public Properties

        /// <summary>
        /// The employer information
        /// </summary>
        [JsonProperty("Ergodotis")]
        public InternalEmployerResponseModel? Employer { get; set; }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public EmployerResponseModel() : base()
        {

        }

        #endregion
    }
}
