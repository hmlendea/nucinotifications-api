using System;
using System.Text.Json;

namespace NuciNotifications.API.IntegrationTests
{
    internal static class EmailTestData
    {
        internal const string Body = "Would you like to join me on a jolly co-op adventure?";
        internal const string CustomSender = "Solaire of Astora";
        internal const string PdfContentBase64 = "JVBERi0xLjQ=";
        internal const string PdfFileName = "report.pdf";
        internal const string Recipient = "vasile.ciupitu@example.net";
        internal const string Subject = "Praise the Sun!";
        internal const string TextContent = "Solaire";
        internal const string TextContentBase64 = "U29sYWlyZQ==";
        internal const string TextFileName = "praise-the-sun.txt";

        internal static string BuildRequest() => JsonSerializer.Serialize(
            new
            {
                recipient = Recipient,
                subject = Subject,
                body = Body
            },
            JsonSerializerOptions.Web);

        internal static string BuildRequestWithSender(string sender) => JsonSerializer.Serialize(
            new
            {
                sender,
                recipient = Recipient,
                subject = Subject,
                body = Body
            },
            JsonSerializerOptions.Web);

        internal static string BuildRequestWithRecipient(string recipient) => JsonSerializer.Serialize(
            new
            {
                recipient,
                subject = Subject,
                body = Body
            },
            JsonSerializerOptions.Web);

        internal static string BuildRequestWithAttachments(params TestAttachment[] attachments) => JsonSerializer.Serialize(
            new
            {
                recipient = Recipient,
                subject = Subject,
                body = Body,
                attachments = Array.ConvertAll(
                    attachments,
                    attachment => new
                    {
                        fileName = attachment.FileName,
                        content = attachment.Content
                    })
            },
            JsonSerializerOptions.Web);

        internal static TestAttachment BuildPdfAttachment() => new()
        {
            FileName = PdfFileName,
            Content = PdfContentBase64
        };

        internal static TestAttachment BuildTextAttachment() => new()
        {
            FileName = TextFileName,
            Content = TextContentBase64
        };
    }
}