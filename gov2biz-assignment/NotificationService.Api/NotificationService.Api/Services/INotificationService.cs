using NotificationService.Api.Models;

namespace NotificationService.Api.Services
{
    public interface INotificationService
    {
        Notification Send(Notification notification);
    }
}
