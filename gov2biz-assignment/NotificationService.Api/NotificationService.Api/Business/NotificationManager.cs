using NotificationService.Api.Models;

namespace NotificationService.Api.Business
{
    public class NotificationManager
    {
        public bool Validate(Notification notification)
        {
            if (string.IsNullOrWhiteSpace(notification.To))
                return false;

            if (string.IsNullOrWhiteSpace(notification.Subject))
                return false;

            if (string.IsNullOrWhiteSpace(notification.TenantId))
                return false;

            return true;
        }

        public Notification Process(Notification notification)
        {
            notification.Sent = true;
            notification.CreatedAt = DateTime.UtcNow;

            return notification;
        }
      }
    }
