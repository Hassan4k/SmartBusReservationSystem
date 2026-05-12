namespace NotificationService.Services
{
    public class NotificationManager
    {
        public string SendNotification(int userId, string message)
        {
            // 🔥 SIMULATE sending email/SMS
            return $"Notification sent to User {userId}: {message}";
        }
    }
}