using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vale.Notification.Interfaces
{
    public interface IEmailProvider
    {
        string ProviderName { get; }
        Task SendAsync(string toEmail, string subject, string htmlBody);
    }
}
