using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Vale.Notification.Interfaces;
using Volo.Abp.DependencyInjection;

namespace Vale.Notification.Services
{
    public class MailgunEmailProvider : IEmailProvider, ITransientDependency
    {
        public string ProviderName => "Mailgun";

        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;

        public MailgunEmailProvider(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _configuration = configuration;
            _httpClient = httpClientFactory.CreateClient("Mailgun");
        }

        public async Task SendAsync(string toEmail, string subject, string htmlBody)
        {
            
        }
    }
}
