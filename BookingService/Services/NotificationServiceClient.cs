using System.Text;
using System.Text.Json;

namespace BookingService.Services
{
    public class NotificationServiceClient
    {
        private readonly HttpClient _httpClient;

        public NotificationServiceClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task SendNotification(int userId, string message)
        {
            var data = new
            {
                userId = userId,
                message = message
            };

            var json = JsonSerializer.Serialize(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            await _httpClient.PostAsync(
            "https://localhost:7256/api/notification/send", content); // 🔥 CHANGE PORT
        }
    }
}