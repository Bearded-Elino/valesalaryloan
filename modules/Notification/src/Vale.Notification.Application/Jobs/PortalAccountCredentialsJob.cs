using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vale.Notification.Args;
using Volo.Abp.BackgroundJobs;
using Volo.Abp.DependencyInjection;

namespace Vale.Notification.Jobs
{
    public class PortalAccountCredentialsJob
        : AsyncBackgroundJob<PortalAccountCredentialsJobArgs>, ITransientDependency
    {
        private readonly IEmailSender _emailSender;
        private readonly ILogger<PortalAccountCredentialsJob> _logger;

        public PortalAccountCredentialsJob(
            IEmailSender emailSender,
            ILogger<PortalAccountCredentialsJob> logger)
        {
            _emailSender = emailSender;
            _logger = logger;
        }

        public override async Task ExecuteAsync(PortalAccountCredentialsJobArgs args)
        {
            var subject = "Your Vale Partner Portal account is ready";
            var body = BuildEmailBody(args);

            try
            {
                await _emailSender.SendAsync(args.HrEmail, subject, body);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Failed to send portal credentials email to {Email} for {Company}",
                    args.HrEmail, args.CompanyName);
                throw; // let ABP's background job retry policy handle it
            }
        }

        private static string BuildEmailBody(PortalAccountCredentialsJobArgs args)
        {
            return $@"
            <p>Hello,</p>
            <p>A partner portal account has been created for <strong>{args.CompanyName}</strong>.</p>
            <p><strong>Username:</strong> {args.HrEmail}<br/>
               <strong>Temporary Password:</strong> {args.TempPassword}</p>
            <p>You'll be asked to set a new password the first time you log in.</p>
            <p><a href=""https://portal.vale.com/login"">Log in to the Vale Partner Portal</a></p>
        ";
        }
    }

}
