using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vale.Employer.Events;
using Vale.Notification.Args;
using Volo.Abp.BackgroundJobs;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EventBus;

namespace Vale.Notification.Handlers
{
    // Vale.Notification/Handlers/PortalAccountCreatedNotificationHandler.cs
    public class PortalAccountCreatedNotificationHandler
        : ILocalEventHandler<PortalAccountCreatedEvent>, ITransientDependency
    {
        private readonly IBackgroundJobManager _backgroundJobManager;

        public PortalAccountCreatedNotificationHandler(IBackgroundJobManager backgroundJobManager)
        {
            _backgroundJobManager = backgroundJobManager;
        }

        public async Task HandleEventAsync(PortalAccountCreatedEvent evt)
        {
            await _backgroundJobManager.EnqueueAsync(new PortalAccountCredentialsJobArgs
            {
                CompanyName = evt.CompanyName,
                HrEmail = evt.HrEmail,
                TempPassword = evt.TempPassword
            });
        }
    }
}
