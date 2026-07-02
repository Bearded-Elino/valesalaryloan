using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vale.Notification.Args
{
    // Vale.Notification/Jobs/PortalAccountCredentialsJobArgs.cs
    [Serializable]
    public class PortalAccountCredentialsJobArgs
    {
        public string CompanyName { get; set; }
        public string HrEmail { get; set; }
        public string TempPassword { get; set; }
    }
}
