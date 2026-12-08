using System.Net;
using System.Net.Mail;
using System.Net.Http;
using System.Threading.Tasks;

using NUnit.Framework;

using NuciAPI.Responses;

namespace NuciNotifications.API.IntegrationTests
{
    [TestFixture]
    public sealed class EmailRetryApiTests
    {
        private const int InitialAttempt = 1;
        private const int AdditionalAttempt = 2;

        private ApiTestHost testHost;
        private HttpClient client;

        [SetUp]
        public void SetUp()
        {
            testHost = new ApiTestHost();
            client = testHost.CreateAuthorisedApiClient();
        }

        [TearDown]
        public void TearDown()
        {
            client.Dispose();
            testHost.Dispose();
        }

        [Test]
        public async Task GivenASmtpTimeoutOnFirstAttempt_WhenDeliveryRecovers_ThenTheRequestIsRetriedAndDelivered()
        {
            testHost.SmtpClient.EnqueueFailure(
                new SmtpException("Connection timed out"));

            using HttpRequestMessage request = ApiRequestExtensions.CreateApiRequest(
                HttpMethod.Post,
                "/Email",
                EmailTestData.BuildRequest());
            using HttpResponseMessage response = await client.SendAsync(request);

            await ApiAssertions.AssertSuccessResponseAsync(response);
            Assert.That(testHost.SmtpClient.SendAttempts, Is.EqualTo(AdditionalAttempt));
        }

        [Test]
        public async Task GivenASmtpTimeoutOnEveryAttempt_WhenRetriesAreExhausted_ThenTheRequestReturnsServiceUnavailable()
        {
            testHost.SmtpClient.EnqueueFailure(
                new SmtpException("Connection timed out"));
            testHost.SmtpClient.EnqueueFailure(
                new SmtpException("Connection timed out"));
            testHost.SmtpClient.EnqueueFailure(
                new SmtpException("Connection timed out"));
            testHost.SmtpClient.EnqueueFailure(
                new SmtpException("Connection timed out"));

            using HttpRequestMessage request = ApiRequestExtensions.CreateApiRequest(
                HttpMethod.Post,
                "/Email",
                EmailTestData.BuildRequest());
            using HttpResponseMessage response = await client.SendAsync(request);

            await ApiAssertions.AssertErrorResponseAsync(
                response,
                HttpStatusCode.ServiceUnavailable,
                NuciApiResponseCodes.ErrorCodes.ServiceDependencyUnavailable);
            Assert.That(testHost.SmtpClient.SendAttempts, Is.EqualTo(4));
        }

        [Test]
        public async Task GivenASmtpFailure_WhenSendingAnEmail_ThenTheOriginalErrorPropagatesWithoutRetry()
        {
            testHost.SmtpClient.EnqueueFailure(
                new SmtpException("Authentication failed"));

            using HttpRequestMessage request = ApiRequestExtensions.CreateApiRequest(
                HttpMethod.Post,
                "/Email",
                EmailTestData.BuildRequest());
            using HttpResponseMessage response = await client.SendAsync(request);

            await ApiAssertions.AssertErrorResponseAsync(
                response,
                HttpStatusCode.InternalServerError,
                "INTERNAL_SERVER_ERROR");
            Assert.That(testHost.SmtpClient.SendAttempts, Is.EqualTo(InitialAttempt));
        }
    }
}