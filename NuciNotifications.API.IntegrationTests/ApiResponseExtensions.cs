using System;
using System.Net.Http;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace NuciNotifications.API.IntegrationTests
{
    internal static class ApiResponseExtensions
    {
        internal static async Task<JsonNode> ReadApiJsonAsync(this HttpResponseMessage response)
        {
            JsonNode body = JsonNode.Parse(await response.Content.ReadAsStringAsync());

            if (body is null)
            {
                throw new InvalidOperationException("The response did not contain a JSON body.");
            }

            return body;
        }
    }
}