using Atom.Web;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ergani
{
    /// <summary>
    /// An agent capable of making API requests to the Ergani web API
    /// </summary>
    public class ErganiClient
    {
        #region Private Members

        /// <summary>
        /// The log in information provided by the <see cref="LogInAsync"/> method
        /// </summary>
        private LogInResponseModel? mLogInInformation;

        #endregion

        #region Public Properties

        /// <summary>
        /// A flag indicating whether to use the test environment or not
        /// </summary>
        public bool ShouldUseTestEnvironment { get; }

        /// <summary>
        /// The credentials
        /// </summary>
        public ErganiCredentials Credentials { get; }

        /// <summary>
        /// The client used to make web requests to the Ergani API
        /// </summary>
        public JWTBearerWebRequestsClient Client { get; }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public ErganiClient(ErganiCredentials credentials, bool shouldUseTestEnvironment = false) : base()
        {
            Credentials = credentials ?? throw new ArgumentNullException(nameof(credentials));
            ShouldUseTestEnvironment = shouldUseTestEnvironment;
            Client = JWTBearerWebRequestsClient.Instance;
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Executes a log in operation and returns credentials that cab be used for accessing the REST endpoints
        /// </summary>
        /// <returns></returns>
        public async Task<WebRequestResult<LogInResponseModel>> LogInAsync()
        {
            var response = await Client.PostAsync<LogInResponseModel>(APIRoutes.GetAuthenticationRoute(ShouldUseTestEnvironment), new AuthenticationRequestModel()
            {
                Username = Credentials.Username,
                Password = Credentials.Password,
                UserType = Credentials.UserType
            }, null);

            if (!response.IsSuccessful)
                return response;

            mLogInInformation = response.Result;

            return response;
        }


        /// <summary>
        /// Executes a refresh operation using the <see cref="LogInResponseModel.RefreshToken"/> to retrieve a new
        /// <see cref="LogInResponseModel.AccessToken"/> and a new <see cref="LogInResponseModel.RefreshToken"/>
        /// </summary>
        /// <returns></returns>
        public async Task<WebRequestResult<LogInResponseModel>> RefreshTokenAsync()
        {
            if (mLogInInformation is null)
                return await LogInAsync();

            var response = await Client.PostAsync<LogInResponseModel>(APIRoutes.GetAuthenticationRefreshRoute(ShouldUseTestEnvironment), new RefreshAuthenticationRequestModel()
            {
                AccessToken = mLogInInformation.AccessToken,
                RefreshToken = mLogInInformation.RefreshToken
            }, null);

            if (!response.IsSuccessful)
                return response;

            mLogInInformation = response.Result;

            return response;
        }

        /// <summary>
        /// Executes a log out operation, invalidating the current <see cref="LogInResponseModel.RefreshToken"/>
        /// </summary>
        /// <returns></returns>
        public async Task<WebRequestResult> LogOutAsync()
        {
            return await Client.PostAsync<object?>(APIRoutes.GetLogoutRoute(ShouldUseTestEnvironment), mLogInInformation?.RefreshToken, null);
        }

        /// <summary>
        /// Looks up the submissions
        /// </summary>
        /// <returns></returns>
        public Task<WebRequestResult<IEnumerable<SubmissionResponseModel>>> LookupSubmissionsAsync() 
            => ExecuteAsync(async x => await Client.GetAsync<IEnumerable<SubmissionResponseModel>>(APIRoutes.GetLookupSubmissionsRoute(ShouldUseTestEnvironment), x.AccessToken));

        /// <summary>
        /// Gets the WRKCardSE documents
        /// </summary>
        /// <returns></returns>
        public Task<WebRequestResult<IEnumerable<DocumentEmbeddedCardResponseModel>>> GetDocumentsAsync()
            => ExecuteAsync(async x =>
            {
                var response = await Client.GetAsync<ErganiJSONWrapperResponseModel<DocumentCardsResponseModel>>(APIRoutes.GetDocumentsRoute(ShouldUseTestEnvironment), x.AccessToken);

                if (!response.IsSuccessful)
                    return response.ToUnsuccessfulWebRequestResult<IEnumerable<DocumentEmbeddedCardResponseModel>>();

                return response.ToSuccessfulWebRequestResult(response.Result.JSON.Cards.Card);
            });

        /// <summary>
        /// Gets the WTODaily documents
        /// </summary>
        /// <returns></returns>
        public Task<WebRequestResult<IEnumerable<WTOResponseModel>>> GetDailyDocumentsAsync()
            => ExecuteAsync(async x =>
            {
                var response = await Client.GetAsync<ErganiJSONWrapperResponseModel<WTOWrapperResponseModel>>(APIRoutes.GetDailyDocumentsRoute(ShouldUseTestEnvironment), x.AccessToken);

                if (!response.IsSuccessful)
                    return response.ToUnsuccessfulWebRequestResult<IEnumerable<WTOResponseModel>>();

                return response.ToSuccessfulWebRequestResult(response.Result.JSON.WTOs.WTO);
            });

        /// <summary>
        /// Post a set of documents
        /// </summary>
        /// <param name="models"> The model</param>
        /// <returns></returns>
        public Task<WebRequestResult<DocumentSubmissionResponseModel>> PostDocumentsAsync(IEnumerable<DocumentCardSubmissionRequestModel> models)
            => ExecuteAsync(async x => await Client.PostAsync<DocumentSubmissionResponseModel>(APIRoutes.GetDocumentsRoute(ShouldUseTestEnvironment), new CardsWrapperRequestModel()
            {
                Cards = new CardsRequestModel() { Cards = models.Select(x => x.ToRequestModel()).ToList() } 
            }, x.AccessToken));

        /// <summary>
        /// Post a document
        /// </summary>
        /// <returns></returns>
        public async Task<WebRequestResult<DocumentSubmissionResponseModel>> PostDocumentAsync(DocumentCardSubmissionRequestModel model)
            => await PostDocumentsAsync([model]);

        /// <summary>
        /// Cancel a document
        /// </summary>
        /// <param name="model"> The model</param>
        /// <returns></returns>
        public Task<WebRequestResult<MessageResponseModel>> CancelDocumentsAsync(CancelDocumentRequestModel model)
            => ExecuteAsync(async x => await Client.PostAsync<MessageResponseModel>(APIRoutes.GetDocumentsRoute(ShouldUseTestEnvironment), model, x.AccessToken));

        /// <summary>
        /// Gets a PDF in Base64 format that represents a document
        /// </summary>
        /// <param name="protocol"> The protocol number of the document</param>
        /// <param name="date"> The date of submission</param>
        /// <returns></returns>
        public Task<WebRequestResult<string>> GetDocumentAsBase64PDFAsync(string protocol, DateOnly date)
            => ExecuteAsync(async x => await Client.GetAsync<string>(APIRoutes.GetDocumentsDownloadRoute(ShouldUseTestEnvironment, protocol, date), x.AccessToken));

        /// <summary>
        /// Gets the services list
        /// </summary>
        /// <returns></returns>
        public Task<WebRequestResult<IEnumerable<ServiceResponseModel>>> WebServicesListAsync()
            => ExecuteAsync(async x => await Client.GetAsync<IEnumerable<ServiceResponseModel>>(APIRoutes.GetServicesListRoute(ShouldUseTestEnvironment), x.AccessToken));

        /// <summary>
        /// Executes EX_BASE_01 service 
        /// </summary>
        /// <param name="model"> The model</param>
        /// <returns></returns>
        public Task<WebRequestResult<EmployerResponseModel>> ExecuteEX_BASE_01ServiceAsync(ExecuteServiceRequestModel model)
            => ExecuteAsync(async x =>
            {
                var response = await Client.PostAsync<EX_BASE_01WrapperResponseModel>(APIRoutes.GetExecuteServiceRoute(ShouldUseTestEnvironment), model, x.AccessToken);

                if (!response.IsSuccessful)
                    return response.ToUnsuccessfulWebRequestResult<EmployerResponseModel>();

                return response.ToSuccessfulWebRequestResult(response.Result.EX_BASE_01.Employer);
            });

        /// <summary>
        /// Executes EX_BASE_02 service 
        /// </summary>
        /// <param name="model"> The model</param>
        /// <returns></returns>
        public Task<WebRequestResult<BranchResponseModel>> ExecuteEX_BASE_02ServiceAsync(ExecuteServiceRequestModel model)
            => ExecuteAsync(async x =>
            {
                var response = await Client.PostAsync<EX_BASE_02WrapperResponseModel>(APIRoutes.GetExecuteServiceRoute(ShouldUseTestEnvironment), model, x.AccessToken);

                if (!response.IsSuccessful)
                    return response.ToUnsuccessfulWebRequestResult<BranchResponseModel>();

                return response.ToSuccessfulWebRequestResult(response.Result.EX_BASE_02.Branch);
            });

        /// <summary>
        /// Executes EX_BASE_03 service 
        /// </summary>
        /// <param name="model"> The model</param>
        /// <returns></returns>
        public Task<WebRequestResult<IEnumerable<WorkTypeResponseModel>>> ExecuteEX_BASE_03ServiceAsync(ExecuteServiceRequestModel model)
            => ExecuteAsync(async x =>
            {
                var response = await Client.PostAsync<EX_BASE_03WrapperResponseModel>(APIRoutes.GetExecuteServiceRoute(ShouldUseTestEnvironment), model, x.AccessToken);

                if (!response.IsSuccessful)
                    return response.ToUnsuccessfulWebRequestResult<IEnumerable<WorkTypeResponseModel>>();

                return response.ToSuccessfulWebRequestResult(response.Result.EX_BASE_03.WorkTypes);
            });

        /// <summary>
        /// Executes EX_BASE_04 service 
        /// </summary>
        /// <param name="model"> The model</param>
        /// <returns></returns>
        public Task<WebRequestResult<MonthReportResponseModel>> ExecuteEX_BASE_04ServiceAsync(ExecuteServiceRequestModel model)
            => ExecuteAsync(async x =>
            {
                var response = await Client.PostAsync<EX_BASE_04WrapperResponseModel>(APIRoutes.GetExecuteServiceRoute(ShouldUseTestEnvironment), model, x.AccessToken);

                if (!response.IsSuccessful)
                    return response.ToUnsuccessfulWebRequestResult<MonthReportResponseModel>();

                return response.ToSuccessfulWebRequestResult(response.Result.EX_BASE_04.MonthReport);
            });

        #endregion

        #region Private Methods

        /// <summary>
        /// Executes the specified <paramref name="action"/> after ensuring that a valid JWT has been retrieved.
        /// </summary>
        /// <typeparam name="T">The type of the result</typeparam>
        /// <param name="action">The action</param>
        /// <returns></returns>
        private async Task<WebRequestResult<T>> ExecuteAsync<T>(Func<LogInResponseModel, Task<WebRequestResult<T>>> action)
            where T : class
        {
            if (mLogInInformation is null)
            {
                var logInResponse = await LogInAsync();

                if (!logInResponse.IsSuccessful)
                    return logInResponse.ToUnsuccessfulWebRequestResult<T>();
            }

            if (mLogInInformation!.HasAccessTokenExpired())
            {
                var refreshResponse = await RefreshTokenAsync();
                if (!refreshResponse.IsSuccessful)
                    return refreshResponse.ToUnsuccessfulWebRequestResult<T>();
            }

            return await action(mLogInInformation!);
        }

        #endregion
    }
}
