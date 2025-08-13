using Newtonsoft.Json;
using System;
using System.Diagnostics.CodeAnalysis;

namespace Ergani
{
    /// <summary>
    /// Represents a WTO
    /// </summary>
    public class WTOResponseModel
    {
        #region Private Members

        /// <summary>
        /// The member of <see cref="Branch"/> property
        /// </summary>
        private string? mBranch;

        /// <summary>
        /// The member of <see cref="RelProtocol"/> property
        /// </summary>
        private string? mRelProtocol;

        /// <summary>
        /// The member of <see cref="Comments"/> property
        /// </summary>
        private string? mComments;

        /// <summary>
        /// The member of <see cref="Employers"/> property
        /// </summary>
        private EmployersWTOResponseModel? mEmployers;

        #endregion

        #region Public Properties

        /// <summary>
        /// The branch
        /// </summary>
        [AllowNull]
        [JsonProperty("f_aa_pararthmatos")]
        public string Branch
        {
            get => mBranch ?? string.Empty;
            set => mBranch = value;
        }

        /// <summary>
        /// The protocol
        /// </summary>
        [AllowNull]
        [JsonProperty("f_rel_protocol")]
        public string RelProtocol
        {
            get => mRelProtocol ?? string.Empty;
            set => mRelProtocol = value;
        }

        /// <summary>
        /// The rel date
        /// </summary>
        [JsonProperty("f_rel_date")]
        public DateOnly  RelDate { get; set; }

        /// <summary>
        /// The comments
        /// </summary>
        [AllowNull]
        [JsonProperty("f_comments")]
        public string Comments
        {
            get => mComments ?? string.Empty;
            set => mComments = value;
        }

        /// <summary>
        /// The from date
        /// </summary>
        [JsonProperty("f_from_date")]
        public DateOnly FromDate { get; set; }

        /// <summary>
        /// The to date
        /// </summary>
        [JsonProperty("f_to_date")]
        public DateOnly ToDate { get; set; }

        /// <summary>
        /// The employers
        /// </summary>
        [AllowNull]
        [JsonProperty("Ergazomenoi")]
        public EmployersWTOResponseModel Employers
        {
            get => mEmployers ?? new ();
            set => mEmployers = value;
        }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public WTOResponseModel() : base()
        {

        }

        #endregion
    }
}
