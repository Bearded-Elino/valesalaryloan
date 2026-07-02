using Vale.Notification.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace Vale.Notification;

public abstract class NotificationController : AbpControllerBase
{
    protected NotificationController()
    {
        LocalizationResource = typeof(NotificationResource);
    }
}
