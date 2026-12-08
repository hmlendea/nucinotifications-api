using System;
using System.Globalization;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;

namespace NuciNotifications.API.IntegrationTests
{
    internal static class ApiRequestExtensions
    {
        internal static HttpRequestMessage CreateApiRequest(
            HttpMethod method,
            string path,
            string json)
            => CreateApiRequest(method, path)
                .WithJsonContent(json);

        internal static HttpRequestMessage CreateApiRequest(
            HttpMethod method,
            string path)
            => new HttpRequestMessage(method, path)
                .WithHeader(ApiHeaders.ClientId, CreateClientId())
                .WithHeader(ApiHeaders.RequestId, CreateRequestId())
                .WithHeader(ApiHeaders.Timestamp, CreateTimestamp(DateTimeOffset.UtcNow));

        internal static HttpRequestMessage CreateApiRequest(
            HttpMethod method,
            string path,
            string clientId,
            string requestId,
            DateTimeOffset timestamp)
            => new HttpRequestMessage(method, path)
                .WithHeader(ApiHeaders.ClientId, clientId)
                .WithHeader(ApiHeaders.RequestId, requestId)
                .WithHeader(ApiHeaders.Timestamp, CreateTimestamp(timestamp));

        internal static HttpRequestMessage WithJsonContent(
            this HttpRequestMessage request,
            string json)
        {
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");

            return request;
        }

        internal static HttpRequestMessage WithApiKey(
            this HttpRequestMessage request,
            string apiKey)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

            return request;
        }

        internal static HttpRequestMessage WithRawAuthorization(
            this HttpRequestMessage request,
            string authorizationValue)
        {
            request.Headers.TryAddWithoutValidation("Authorization", authorizationValue);

            return request;
        }

        internal static HttpRequestMessage WithHmacToken(
            this HttpRequestMessage request,
            string token)
            => request.WithHeader(ApiHeaders.Hmac, Uri.EscapeDataString(token));

        internal static HttpRequestMessage WithHeader(
            this HttpRequestMessage request,
            string name,
            string value)
        {
            request.Headers.Remove(name);
            request.Headers.Add(name, value);

            return request;
        }

        internal static HttpRequestMessage WithoutHeader(
            this HttpRequestMessage request,
            string name)
        {
            request.Headers.Remove(name);

            return request;
        }

        internal static string CreateClientId() => Guid.NewGuid().ToString("N");

        internal static string CreateRequestId() => Guid.NewGuid().ToString().ToUpperInvariant();

        internal static string CreateTimestamp(DateTimeOffset timestamp)
            => timestamp.ToString("O", CultureInfo.InvariantCulture);
    }
}