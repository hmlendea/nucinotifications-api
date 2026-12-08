using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

using NUnit.Framework;

namespace NuciNotifications.API.IntegrationTests
{
    [TestFixture]
    public sealed class EmailDeliveryApiTests
    {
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
        public async Task GivenAValidRequest_WhenSendingAnEmail_ThenTheNotificationIsSubmitted()
        {
            using HttpRequestMessage request = ApiRequestExtensions
                .CreateApiRequest(HttpMethod.Post, "/Email", EmailTestData.BuildRequest());
            using HttpResponseMessage response = await client.SendAsync(request);

            await ApiAssertions.AssertSuccessResponseAsync(response);
            Assert.That(testHost.SmtpClient.SendAttempts, Is.EqualTo(1));
            Assert.That(testHost.SmtpClient.SentEmails, Has.Count.EqualTo(1));
            Assert.That(testHost.SmtpClient.SentEmails[0].Recipients, Is.EqualTo(new[] { EmailTestData.Recipient }));
            Assert.That(testHost.SmtpClient.SentEmails[0].Subject, Is.EqualTo(EmailTestData.Subject));
            Assert.That(testHost.SmtpClient.SentEmails[0].Body, Is.EqualTo(EmailTestData.Body));
            Assert.That(testHost.SmtpClient.SentEmails[0].SenderAddress, Is.EqualTo(ApiTestHost.SmtpUsername));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public async Task GivenNoUsableSender_WhenSendingAnEmail_ThenTheConfiguredSenderNameIsUsed(string sender)
        {
            string json = sender is null
                ? EmailTestData.BuildRequest()
                : EmailTestData.BuildRequestWithSender(sender);
            using HttpRequestMessage request = ApiRequestExtensions
                .CreateApiRequest(HttpMethod.Post, "/Email", json);
            using HttpResponseMessage response = await client.SendAsync(request);

            await ApiAssertions.AssertSuccessResponseAsync(response);
            Assert.That(testHost.SmtpClient.SentEmails[0].SenderName, Is.EqualTo(ApiTestHost.SenderName));
        }

        [Test]
        public async Task GivenARequestedSender_WhenSendingAnEmail_ThenTheRequestedSenderNameIsUsed()
        {
            using HttpRequestMessage request = ApiRequestExtensions.CreateApiRequest(
                HttpMethod.Post,
                "/Email",
                EmailTestData.BuildRequestWithSender(EmailTestData.CustomSender));
            using HttpResponseMessage response = await client.SendAsync(request);

            await ApiAssertions.AssertSuccessResponseAsync(response);
            Assert.That(testHost.SmtpClient.SentEmails[0].SenderName, Is.EqualTo(EmailTestData.CustomSender));
        }

        [Test]
        public async Task GivenMultipleAttachments_WhenSendingAnEmail_ThenEveryAttachmentIsSubmitted()
        {
            string json = EmailTestData.BuildRequestWithAttachments(
                EmailTestData.BuildTextAttachment(),
                EmailTestData.BuildPdfAttachment());
            using HttpRequestMessage request = ApiRequestExtensions
                .CreateApiRequest(HttpMethod.Post, "/Email", json);
            using HttpResponseMessage response = await client.SendAsync(request);

            await ApiAssertions.AssertSuccessResponseAsync(response);
            Assert.That(testHost.SmtpClient.SentEmails[0].Attachments, Has.Length.EqualTo(2));
            Assert.That(testHost.SmtpClient.SentEmails[0].Attachments[0].FileName, Is.EqualTo(EmailTestData.TextFileName));
            Assert.That(testHost.SmtpClient.SentEmails[0].Attachments[1].FileName, Is.EqualTo(EmailTestData.PdfFileName));
        }

        [Test]
        public async Task GivenATextAttachment_WhenSendingAnEmail_ThenTheContentIsTransportedUnchanged()
        {
            string json = EmailTestData.BuildRequestWithAttachments(EmailTestData.BuildTextAttachment());
            using HttpRequestMessage request = ApiRequestExtensions
                .CreateApiRequest(HttpMethod.Post, "/Email", json);
            using HttpResponseMessage response = await client.SendAsync(request);

            await ApiAssertions.AssertSuccessResponseAsync(response);
            Assert.That(
                testHost.SmtpClient.SentEmails[0].Attachments[0].Content,
                Is.EqualTo(System.Convert.FromBase64String(EmailTestData.TextContentBase64)));
        }

        [Test]
        public async Task GivenAPdfAttachment_WhenSendingAnEmail_ThenThePdfMediaTypeIsApplied()
        {
            string json = EmailTestData.BuildRequestWithAttachments(EmailTestData.BuildPdfAttachment());
            using HttpRequestMessage request = ApiRequestExtensions
                .CreateApiRequest(HttpMethod.Post, "/Email", json);
            using HttpResponseMessage response = await client.SendAsync(request);

            await ApiAssertions.AssertSuccessResponseAsync(response);
            Assert.That(testHost.SmtpClient.SentEmails[0].Attachments[0].MediaType, Is.EqualTo("application/pdf"));
        }

        [Test]
        public async Task GivenNoAttachments_WhenSendingAnEmail_ThenNoFilesAreSubmitted()
        {
            using HttpRequestMessage request = ApiRequestExtensions
                .CreateApiRequest(HttpMethod.Post, "/Email", EmailTestData.BuildRequest());
            using HttpResponseMessage response = await client.SendAsync(request);

            await ApiAssertions.AssertSuccessResponseAsync(response);
            Assert.That(testHost.SmtpClient.SentEmails[0].Attachments, Is.Empty);
        }

        [Test]
        public async Task GivenAnInvalidRecipientAddress_WhenSendingAnEmail_ThenTheRequestIsRejected()
        {
            string json = EmailTestData.BuildRequestWithRecipient("Grumpy Cat");
            using HttpRequestMessage request = ApiRequestExtensions
                .CreateApiRequest(HttpMethod.Post, "/Email", json);
            using HttpResponseMessage response = await client.SendAsync(request);

            await ApiAssertions.AssertErrorResponseAsync(
                response,
                HttpStatusCode.BadRequest,
                "BAD_REQUEST");
            Assert.That(testHost.SmtpClient.SendAttempts, Is.Zero);
        }
    }
}