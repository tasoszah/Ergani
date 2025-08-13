using Newtonsoft.Json;
using System.Diagnostics.CodeAnalysis;

namespace Ergani
{
    /// <summary>
    /// Represents a wrapper for a WTO 
    /// </summary>
    public class  WTOWrapperResponseModel
    {
        #region Private Members

        /// <summary>
        /// The member of <see cref="mWTOs"/> property
        /// </summary>
        private WTOsResponseModel? mWTOs;

        #endregion

        #region Public Properties

        /// <summary>
        /// The WTOs
        /// </summary>
        [AllowNull]
        [JsonProperty("WTOS")]
        public WTOsResponseModel WTOs
        {
            get => mWTOs ?? new ();
            set => mWTOs = value;
        }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public WTOWrapperResponseModel() : base()
        {

        }

        #endregion

    }
}
