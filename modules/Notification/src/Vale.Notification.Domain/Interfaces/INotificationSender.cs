using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vale.Notification.Interfaces
{
    public interface INotificationSender
    {
        Task SendEmailAsync(string to, string subject, string htmlBody);
        Task SendSmsAsync(string to, string message);
    }
}
