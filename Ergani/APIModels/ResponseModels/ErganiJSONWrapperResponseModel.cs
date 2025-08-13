using Newtonsoft.Json;
using System.Diagnostics.CodeAnalysis;

namespace Ergani
{
    /// <summary>
    /// Represents a wrapper for a JSON object
    /// </summary>
    /// <typeparam name="T">The type of the data</typeparam>
    public class ErganiJSONWrapperResponseModel<T>
        where T : class, new()
    {
        #region Private Members

        /// <summary>
        /// The member of the <see cref="Title"/> property
        /// </summary>
        private string? mTitle;

        /// <summary>
        /// The member of the <see cref="JSON"/> property
        /// </summary>
        private T? mJSON;

        #endregion

        #region Public Properties

        /// <summary>
        /// The title
        /// </summary>
        [AllowNull]
        [JsonProperty("title")]
        public string Title
        {
            get => mTitle ?? string.Empty;

            set => mTitle = value;
        }

        /// <summary>
        /// The JSON data
        /// </summary>
        [AllowNull]
        [JsonProperty("json")]
        public T JSON
        {
            get => mJSON ??= new();

            set => mJSON = value;
        }

        #endregion

        #region Contructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public ErganiJSONWrapperResponseModel() : base()
        {

        }

        #endregion
    }
}
