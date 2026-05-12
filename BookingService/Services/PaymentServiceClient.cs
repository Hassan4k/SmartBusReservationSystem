using System.Text;
using System.Text.Json;

namespace BookingService.Services
{
    public class PaymentServiceClient
    {
        private readonly HttpClient _httpClient;

        public PaymentServiceClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<bool> ProcessPayment(int bookingId, double amount)
        {
            var data = new
            {
                bookingId = bookingId,
                amount = amount
            };

            var json = JsonSerializer.Serialize(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                var response = await _httpClient.PostAsync(
                    "https://localhost:7292/api/payment/pay", content);

                var result = await response.Content.ReadAsStringAsync();

                Console.WriteLine("🔥 STATUS: " + response.StatusCode);
                Console.WriteLine("🔥 RESPONSE: " + result);

                if (!response.IsSuccessStatusCode)
                    return false;

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("🔥 ERROR: " + ex.Message);
                return false;
            }
        }
    }
}