using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

using NUnit.Framework;

namespace NuciNotifications.API.IntegrationTests
{
    [TestFixture]
    public sealed class EmailAuthenticationApiTests
    {
        private ApiTestHost testHost;
        private HttpClient client;

        [SetUp]
        public void SetUp()
        {
            testHost = new ApiTestHost();
            client = testHost.CreateApiClient();
        }

        [TearDown]
        public void TearDown()
        {
            client.Dispose();
            testHost.Dispose();
        }

        [Test]
        public async Task GivenNoAuthorizationHeader_WhenSendingAnEmail_ThenTheRequestIsUnauthorised()
        {
            using HttpRequestMessage request = ApiRequestExtensions
                .CreateApiRequest(HttpMethod.Post, "/Email", EmailTestData.BuildRequest());
            using HttpResponseMessage response = await client.SendAsync(request);

            await ApiAssertions.AssertErrorResponseAsync(
                response,
                HttpStatusCode.Unauthorized,
                "AUTHENTICATION_FAILURE");
            Assert.That(testHost.SmtpClient.SendAttempts, Is.Zero);
        }

        [Test]
        public async Task GivenAnEmptyAuthorizationHeader_WhenSendingAnEmail_ThenTheRequestIsUnauthorised()
        {
            using HttpRequestMessage request = ApiRequestExtensions.CreateApiRequest(
                HttpMethod.Post,
                "/Email",
                EmailTestData.BuildRequest())
                .WithRawAuthorization(string.Empty);
            using HttpResponseMessage response = await client.SendAsync(request);

            await ApiAssertions.AssertErrorResponseAsync(
                response,
                HttpStatusCode.Unauthorized,
                "AUTHENTICATION_FAILURE");
        }

        [Test]
        public async Task GivenAnInvalidApiKey_WhenSendingAnEmail_ThenTheRequestIsUnauthorised()
        {
            using HttpRequestMessage request = ApiRequestExtensions.CreateApiRequest(
                HttpMethod.Post,
                "/Email",
                EmailTestData.BuildRequest()).WithApiKey("wrong-key");
            using HttpResponseMessage response = await client.SendAsync(request);

            await ApiAssertions.AssertErrorResponseAsync(
                response,
                HttpStatusCode.Unauthorized,
                "AUTHENTICATION_FAILURE");
        }

        [Test]
        public async Task GivenTheCorrectApiKey_WhenSendingAnEmail_ThenTheRequestIsAccepted()
        {
            using HttpRequestMessage request = ApiRequestExtensions.CreateApiRequest(
                HttpMethod.Post,
                "/Email",
                EmailTestData.BuildRequest()).WithApiKey(ApiTestHost.ApiKey);
            using HttpResponseMessage response = await client.SendAsync(request);

            await ApiAssertions.AssertSuccessResponseAsync(response);
        }

        [Test]
        public async Task GivenAHeaderOnlyAuthorizationValue_WhenSendingAnEmail_ThenTheRequestFailsWithNoCredentials()
        {
            using HttpRequestMessage request = ApiRequestExtensions.CreateApiRequest(
                HttpMethod.Post,
                "/Email",
                EmailTestData.BuildRequest()).WithRawAuthorization("NoCredentials");
            using HttpResponseMessage response = await client.SendAsync(request);

            await ApiAssertions.AssertErrorResponseAsync(
                response,
                HttpStatusCode.Unauthorized,
                "AUTHENTICATION_FAILURE");
        }

        [Test]
        public async Task GivenTheHeaderRegistrationTestScheme_WhenSendingAnEmail_ThenTheRequestFailsUncorrectCredentials()
        {
            using HttpRequestMessage request = ApiRequestExtensions.CreateApiRequest(
                HttpMethod.Post,
                "/Email",
                EmailTestData.BuildRequest()).WithRawAuthorization("Basic NucileRullz!");
            using HttpResponseMessage response = await client.SendAsync(request);

            await ApiAssertions.AssertErrorResponseAsync(
                response,
                HttpStatusCode.Unauthorized,
                "AUTHENTICATION_FAILURE");
        }
    }
}