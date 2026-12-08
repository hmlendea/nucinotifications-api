using System.Net;
using System.Net.Http;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

using NUnit.Framework;

using NuciAPI.Responses;

namespace NuciNotifications.API.IntegrationTests
{
    internal static class ApiAssertions
    {
        internal static async Task AssertSuccessResponseAsync(HttpResponseMessage response)
        {
            JsonNode body = await response.ReadApiJsonAsync();

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(body["success"]!.GetValue<bool>(), Is.True);
            Assert.That(body["code"]!.GetValue<string>(), Is.EqualTo(NuciApiResponseCodes.SuccessCodes.Default));
            Assert.That(body["message"]!.GetValue<string>(), Is.EqualTo(NuciApiResponseMessages.SuccessMessages.Default));
        }

        internal static async Task AssertErrorResponseAsync(
            HttpResponseMessage response,
            HttpStatusCode expectedStatusCode,
            string expectedCode)
        {
            JsonNode body = await response.ReadApiJsonAsync();

            Assert.That(response.StatusCode, Is.EqualTo(expectedStatusCode));
            Assert.That(response.Content.Headers.ContentType!.MediaType, Is.EqualTo("application/json"));
            Assert.That(body["success"]!.GetValue<bool>(), Is.False);
            Assert.That(body["code"]!.GetValue<string>(), Is.EqualTo(expectedCode));
            Assert.That(body["hmac"], Is.Null);
        }
    }
}