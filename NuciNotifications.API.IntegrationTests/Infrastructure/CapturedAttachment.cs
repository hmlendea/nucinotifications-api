using System.IO;
using System.Net.Mail;
using System.Net.Mime;

namespace NuciNotifications.API.IntegrationTests.Infrastructure
{
    internal sealed class CapturedAttachment
    {
        internal byte[] Content { get; set; } = [];

        internal string FileName { get; set; } = string.Empty;

        internal string MediaType { get; set; } = string.Empty;

        internal TransferEncoding TransferEncoding { get; set; }

        internal static CapturedAttachment From(Attachment attachment)
        {
            using MemoryStream content = new();

            attachment.ContentStream.CopyTo(content);

            return new CapturedAttachment
            {
                Content = content.ToArray(),
                FileName = attachment.Name,
                MediaType = attachment.ContentType.MediaType,
                TransferEncoding = attachment.TransferEncoding
            };
        }
    }
}