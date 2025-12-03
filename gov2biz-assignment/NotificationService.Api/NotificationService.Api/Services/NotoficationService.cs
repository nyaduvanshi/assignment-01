using NotificationService.Api.Business;
using NotificationService.Api.Models;

namespace NotificationService.Api.Services
{
    public class NotificationService : INotificationService
    {
        private readonly NotificationManager _manager;

        public NotificationService()
        {
            _manager = new NotificationManager();
        }

        public Notification Send(Notification notification)
        {
            if (!_manager.Validate(notification))
                throw new ArgumentException("Invalid notification request");

            var result = _manager.Process(notification);

            Console.WriteLine($"[NOTIFICATION] {result.To} - {result.Subject}");

            return result;
        }
    }
}
