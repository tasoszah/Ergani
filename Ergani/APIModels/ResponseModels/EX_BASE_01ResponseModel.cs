using Newtonsoft.Json;
using System.Diagnostics.CodeAnalysis;

namespace Ergani
{
    /// <summary>
    /// Represents an EX_BASE_01 document
    /// </summary>
    public class EX_BASE_01ResponseModel
    {
        #region Private Members

        /// <summary>
        /// The member of the <see cref="Employer"/> property
        /// </summary>
        private EmployerResponseModel? mEmployer;

        #endregion

        #region Public Properties

        /// <summary>
        /// The employer information
        /// </summary>
        [AllowNull]
        [JsonProperty("Ergodotis")]
        public EmployerResponseModel Employer
        {
            get => mEmployer ??= new();

            set => mEmployer = value;
        }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public EX_BASE_01ResponseModel() : base()
        {

        }

        #endregion
    }
}
