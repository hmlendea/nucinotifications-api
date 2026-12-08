using System.Collections.Generic;
using System.Net.Http;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using NuciNotifications.API.IntegrationTests.Infrastructure;
using NuciNotifications.API.Service;

namespace NuciNotifications.API.IntegrationTests
{
    internal sealed class ApiTestHost : WebApplicationFactory<Program>
    {
        internal const string ApiKey = "NucileRullz!";
        internal const string ClientIpAddress = "127.0.0.1";
        internal const string SenderName = "Nucilandia Notifier";
        internal const string SmtpHost = "smtp.example.com";
        internal const string SmtpPassword = "P@ssw0rd!";
        internal const string SmtpUsername = "ilarion.pintilie@nucilandia.ro";

        private const string DefaultMaximumAttempts = "3";

        private readonly Dictionary<string, string> configurationOverrides;

        internal RecordingSmtpClient SmtpClient { get; } = new();

        internal ApiTestHost()
            : this(new Dictionary<string, string>())
        {
        }

        internal ApiTestHost(Dictionary<string, string> configurationOverrides)
        {
            this.configurationOverrides = configurationOverrides;
        }

        internal HttpClient CreateApiClient()
        {
            HttpClient client = CreateClient();

            client.DefaultRequestHeaders.Add(ApiHeaders.ForwardedFor, ClientIpAddress);

            return client;
        }

        internal HttpClient CreateAuthorisedApiClient()
        {
            HttpClient client = CreateApiClient();

            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", ApiKey);

            return client;
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Production");

            builder.ConfigureAppConfiguration((_, configurationBuilder) =>
                configurationBuilder.AddInMemoryCollection(BuildConfiguration()));

            builder.ConfigureServices(services =>
            {
                services.RemoveAll<ISmtpClient>();
                services.AddSingleton<ISmtpClient>(SmtpClient);
            });
        }

        private Dictionary<string, string?> BuildConfiguration()
        {
            Dictionary<string, string?> configuration = new()
            {
                ["securitySettings:apiKey"] = ApiKey,
                ["smtpSettings:host"] = SmtpHost,
                ["smtpSettings:port"] = "587",
                ["smtpSettings:username"] = SmtpUsername,
                ["smtpSettings:password"] = SmtpPassword,
                ["smtpSettings:senderName"] = SenderName,
                ["smtpSettings:maximumAttempts"] = DefaultMaximumAttempts,
                ["smtpSettings:delayBetweenAttemptsInSeconds"] = "0",
                ["nuciLoggerSettings:isFileOutputEnabled"] = "false",
                ["nuciLoggerSettings:logFilePath"] = "nucinotifications-api-integration-tests.log"
            };

            foreach (KeyValuePair<string, string> configurationOverride in configurationOverrides)
            {
                configuration[configurationOverride.Key] = configurationOverride.Value;
            }

            return configuration;
        }
    }
}