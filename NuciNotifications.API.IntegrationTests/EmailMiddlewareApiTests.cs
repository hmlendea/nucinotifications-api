using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

using NUnit.Framework;

namespace NuciNotifications.API.IntegrationTests
{
    [TestFixture]
    public sealed class EmailMiddlewareApiTests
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
        public async Task GivenTheCorrectApiKey_WhenRequestingAnUnknownRoute_ThenTheRequestIsNotFound()
        {
            using HttpRequestMessage request = ApiRequestExtensions.CreateApiRequest(
                HttpMethod.Get,
                "/unknown-endpoint")
                .WithApiKey(ApiTestHost.ApiKey);
            using HttpResponseMessage response = await client.SendAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        }

        [Test]
        public async Task GivenAnUnsupportedHttpMethod_WhenCallingTheEmailEndpoint_ThenTheRequestIsMethodNotAllowed()
        {
            using HttpRequestMessage request = ApiRequestExtensions.CreateApiRequest(
                HttpMethod.Get,
                "/Email")
                .WithApiKey(ApiTestHost.ApiKey);
            using HttpResponseMessage response = await client.SendAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.MethodNotAllowed));
        }

        [Test]
        public async Task GivenMissingClientIdHeader_WhenSendingAnEmail_ThenTheRequestIsBadRequest()
        {
            using HttpRequestMessage request = ApiRequestExtensions.CreateApiRequest(
                HttpMethod.Post,
                "/Email",
                EmailTestData.BuildRequest())
                .WithoutHeader("X-Client-ID");
            using HttpResponseMessage response = await client.SendAsync(request);

            await ApiAssertions.AssertErrorResponseAsync(
                response,
                HttpStatusCode.BadRequest,
                "BAD_REQUEST");
        }

        [Test]
        public async Task GivenMissingTimestampHeader_WhenSendingAnEmail_ThenTheRequestIsBadRequest()
        {
            using HttpRequestMessage request = ApiRequestExtensions.CreateApiRequest(
                HttpMethod.Post,
                "/Email",
                EmailTestData.BuildRequest())
                .WithoutHeader("X-Timestamp");
            using HttpResponseMessage response = await client.SendAsync(request);

            await ApiAssertions.AssertErrorResponseAsync(
                response,
                HttpStatusCode.BadRequest,
                "BAD_REQUEST");
        }

        [Test]
        public async Task GivenMissingRequestIdHeader_WhenSendingAnEmail_ThenTheRequestIsBadRequest()
        {
            using HttpRequestMessage request = ApiRequestExtensions.CreateApiRequest(
                HttpMethod.Post,
                "/Email",
                EmailTestData.BuildRequest())
                .WithoutHeader("X-Request-ID");
            using HttpResponseMessage response = await client.SendAsync(request);

            await ApiAssertions.AssertErrorResponseAsync(
                response,
                HttpStatusCode.BadRequest,
                "BAD_REQUEST");
        }

        [Test]
        public async Task GivenEmptyRequestBodyWithNoContentType_WhenSendingAnEmail_ThenTheRequestIsUnsupportedMediaType()
        {
            using HttpRequestMessage request = ApiRequestExtensions.CreateApiRequest(
                HttpMethod.Post,
                "/Email")
                .WithApiKey(ApiTestHost.ApiKey);
            using HttpResponseMessage response = await client.SendAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.UnsupportedMediaType));
        }

        [Test]
        public async Task GivenMalformedJsonBody_WhenSendingAnEmail_ThenTheRequestReturnsAnErrorBody()
        {
            using HttpRequestMessage request = ApiRequestExtensions.CreateApiRequest(
                HttpMethod.Post,
                "/Email",
                "{not valid json}")
                .WithApiKey(ApiTestHost.ApiKey);
            using HttpResponseMessage response = await client.SendAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Content.Headers.ContentType!.MediaType, Is.EqualTo("application/problem+json"));
        }
    }
}