using Newtonsoft.Json;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace Ergani
{
    /// <summary>
    /// Represents a list of employers' WTOs
    /// </summary>
    public class EmployersWTOResponseModel
    {
        #region Private Members

        /// <summary>
        /// The member of the <see cref="EmployersWTO"/> property
        /// </summary>
        private IEnumerable<EmployerWTOResponseModel>? mEmployersWTO;

        #endregion

        #region Public Properties

        /// <summary>
        /// The list 
        /// </summary>
        [AllowNull]
        [JsonProperty("ErgazomenoiWTO")]
        public IEnumerable<EmployerWTOResponseModel> EmployersWTO
        {
            get => mEmployersWTO ?? Enumerable.Empty<EmployerWTOResponseModel>();
            set => mEmployersWTO = value;
        }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public EmployersWTOResponseModel() : base()
        {

        }

        #endregion
    }
}
