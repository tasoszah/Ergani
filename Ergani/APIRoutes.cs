using System;

namespace Ergani
{
    /// <summary>
    /// The API routes
    /// </summary>
    public static class APIRoutes
    {
        /// <summary>
        /// The production route
        /// </summary>
        public const string ProductionRoute = "Documentation doesn't have it, wtf?";

        /// <summary>
        /// The testing route
        /// </summary>
        public const string TestingRoute = "https://trialv2eservices.yeka.gr/WebservicesAPI/Api/";

        /// <summary>
        /// Gets the base route for the API based on whether to use the test environment or not
        /// </summary>
        /// <param name="shouldUseTestEnvironment">The flag indicating whether the test environment should be used</param>
        public static string GetBaseRoute(bool shouldUseTestEnvironment)
        {
            if (shouldUseTestEnvironment)
                return TestingRoute;

            return ProductionRoute;
        }

        /// <summary>
        /// The authentication route
        /// </summary>
        public static string GetAuthenticationRoute(bool shouldUseTestEnvironment)
            => $"{GetBaseRoute(shouldUseTestEnvironment)}Authentication";

        /// <summary>
        /// The authentication refresh route
        /// </summary>
        public static string GetAuthenticationRefreshRoute(bool shouldUseTestEnvironment)
            => $"{GetBaseRoute(shouldUseTestEnvironment)}Authentication/Refresh";

        /// <summary>
        /// The logout route
        /// </summary>
        public static string GetLogoutRoute(bool shouldUseTestEnvironment)
            => $"{GetBaseRoute(shouldUseTestEnvironment)}Authentication/Logout";

        /// <summary>
        /// The lookup submissions route
        /// </summary>
        public static string GetLookupSubmissionsRoute(bool shouldUseTestEnvironment)
            => $"{GetBaseRoute(shouldUseTestEnvironment)}Lookup/Submissions";

        /// <summary>
        /// The documents route for WRKCardSE code 
        /// </summary>
        public static string GetDocumentsRoute(bool shouldUseTestEnvironment)
            => $"{GetBaseRoute(shouldUseTestEnvironment)}Documents/WRKCardSE";

        /// <summary>
        /// The documents route for WTODaily code 
        /// </summary>
        public static string GetDailyDocumentsRoute(bool shouldUseTestEnvironment)
            => $"{GetBaseRoute(shouldUseTestEnvironment)}Documents/WTODaily";

        /// <summary>
        /// The route for canceling the submission of documents
        /// </summary>
        public static string GetCancelSubmissionOfDocumentsRoute(bool shouldUseTestEnvironment)
            => $"{GetBaseRoute(shouldUseTestEnvironment)}Documents/CancelSubmittedDocument";

        /// <summary>
        /// The route for downloading the documents
        /// </summary>
        public static string GetDocumentsDownloadRoute(bool shouldUseTestEnvironment, string protocolNumber, DateOnly date)
            => $"{GetBaseRoute(shouldUseTestEnvironment)}Documents/WRKCardSE?protocol=" + protocolNumber + "&submittedDate=" + date.ToString("yyyymmdd");

        /// <summary>
        /// The services list route
        /// </summary>
        public static string GetServicesListRoute(bool shouldUseTestEnvironment)
            => $"{GetBaseRoute(shouldUseTestEnvironment)}WebServices/ServicesList";

        /// <summary>
        /// The execute service route
        /// </summary>
        public static string GetExecuteServiceRoute(bool shouldUseTestEnvironment)
            => $"{GetBaseRoute(shouldUseTestEnvironment)}WebServices/ExecuteService";
    }
}
