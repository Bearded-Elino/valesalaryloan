using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using RestSharp;
using RestSharp.Authenticators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mime;
using System.Text;
using System.Threading.Tasks;
using Vale.Notification.Interfaces;
using Volo.Abp.DependencyInjection;

namespace Vale.Notification.Services
{
    public class MailgunEmailProvider : IEmailProvider, ITransientDependency
    {
        public string ProviderName => "Mailgun";

        private readonly ILogger<MailgunEmailProvider> _logger;
        private readonly string _apiKey;
        private readonly string _domain;
        private readonly string _baseUrl;
        private readonly string _from;

        public MailgunEmailProvider(IConfiguration configuration, ILogger<MailgunEmailProvider> logger)
        {
            _logger = logger;
            var s = configuration.GetSection("Mailgun");
            _apiKey = s["Key"] ?? string.Empty;
            _domain = s["Domain"] ?? string.Empty;
            _baseUrl = s["BaseUrl"] ?? string.Empty;
            _from = s["From"] ?? string.Empty;

            if (string.IsNullOrWhiteSpace(_apiKey) || string.IsNullOrWhiteSpace(_domain) ||
                string.IsNullOrWhiteSpace(_baseUrl) || string.IsNullOrWhiteSpace(_from))
                _logger.LogWarning("[MailgunEmailProvider] Incomplete Mailgun configuration. Check appsettings.");
        }

        public async Task SendAsync(string toEmail, string subject, string htmlBody)
        {
            _logger.LogInformation("[MailgunEmailProvider] Sending to '{To}', Subject: '{Subject}'", toEmail, subject);
            await SendInternalAsync(toEmail, subject, htmlBody, null, null, null);
            _logger.LogInformation("[MailgunEmailProvider] Sent successfully to '{To}'", toEmail);
        }

        public async Task SendWithAttachmentAsync(
            string to, string subject, string htmlBody,
            byte[]? attachmentBytes, string? fileName, string? contentType)
        {
            _logger.LogInformation(
                "[MailgunEmailProvider] Sending with attachment '{FileName}' to '{To}'", fileName, to);
            await SendInternalAsync(to, subject, htmlBody, attachmentBytes, fileName, contentType);
            _logger.LogInformation("[MailgunEmailProvider] Sent with attachment to '{To}'", to);
        }

        private async Task SendInternalAsync(
            string to, string subject, string htmlBody,
            byte[]? attachmentBytes, string? fileName, string? contentType)
        {
            var options = new RestSharp.RestClientOptions
            {
                BaseUrl = new Uri($"{_baseUrl.TrimEnd('/')}/{_domain}"),
                Authenticator = new HttpBasicAuthenticator("api", _apiKey)
            };

            using var client = new RestClient(options);
            var request = new RestRequest("messages", Method.Post);
            request.AddParameter("from", _from);
            request.AddParameter("to", to);
            request.AddParameter("subject", subject);
            request.AddParameter("html", htmlBody);
            request.AddParameter("o:tracking", "no");
            request.AddParameter("o:tracking-clicks", "no");
            request.AddParameter("o:tracking-opens", "no");

            if (attachmentBytes != null && !string.IsNullOrWhiteSpace(fileName))
                request.AddFile("attachment", attachmentBytes, fileName,
                    contentType ?? MediaTypeNames.Application.Octet);

            var response = await client.ExecuteAsync(request);

            if (!response.IsSuccessful)
            {
                _logger.LogError("[MailgunEmailProvider] Failed. Status: {Status}, Body: {Body}",
                    response.StatusCode, response.Content);
                throw new InvalidOperationException(
                    $"Mailgun failed (HTTP {(int)response.StatusCode}): {response.Content}");
            }
        }
    }
}