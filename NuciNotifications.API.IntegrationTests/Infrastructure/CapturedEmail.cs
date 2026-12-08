using System.Linq;
using System.Net.Mail;

namespace NuciNotifications.API.IntegrationTests.Infrastructure
{
    internal sealed class CapturedEmail
    {
        internal string Body { get; set; } = string.Empty;

        internal string SenderAddress { get; set; } = string.Empty;

        internal string SenderName { get; set; } = string.Empty;

        internal string Subject { get; set; } = string.Empty;

        internal string[] Recipients { get; set; } = [];

        internal CapturedAttachment[] Attachments { get; set; } = [];

        internal static CapturedEmail From(MailMessage message) => new()
        {
            Body = message.Body,
            SenderAddress = message.From.Address,
            SenderName = message.From.DisplayName,
            Subject = message.Subject,
            Recipients = [.. message.To.Select(recipient => recipient.Address)],
            Attachments = [.. message.Attachments.Select(CapturedAttachment.From)]
        };
    }
}