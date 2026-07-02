using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vale.Notification.Interfaces
{
    public interface ISmsProvider
    {
        string ProviderName { get; }
        Task SendAsync(string toPhoneNumber, string message);
    }
}
