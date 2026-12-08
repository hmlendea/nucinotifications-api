using System;
using System.Collections.Generic;
using System.Net.Mail;

using NuciNotifications.API.Service;

namespace NuciNotifications.API.IntegrationTests.Infrastructure
{
    internal sealed class RecordingSmtpClient : ISmtpClient
    {
        private readonly Queue<Exception> pendingFailures = new();

        internal List<CapturedEmail> SentEmails { get; } = [];

        internal int SendAttempts { get; private set; }

        internal void EnqueueFailure(Exception exception) => pendingFailures.Enqueue(exception);

        public void Send(MailMessage message)
        {
            SendAttempts += 1;

            if (pendingFailures.Count > 0)
            {
                throw pendingFailures.Dequeue();
            }

            SentEmails.Add(CapturedEmail.From(message));
        }
    }
}