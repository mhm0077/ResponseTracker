using System.Text;
using System.Text.Json;

namespace ResponseTracker.Services;

public interface ISmsService
{
    Task<(bool success, string message)> SendAsync(string phoneNumber, string text);
}

public class PishgamRayanSmsService(IConfiguration config, ILogger<PishgamRayanSmsService> logger) : ISmsService
{
    private readonly string _apiKey = config["Sms:ApiKey"] ?? string.Empty;
    private readonly string _senderNumber = config["Sms:SenderPhoneNumber"] ?? string.Empty;
    private const string ApiUrl = "https://smsapi.pishgamrayan.com/Messages/Send";

    public async Task<(bool success, string message)> SendAsync(string phoneNumber, string text)
    {
        if (string.IsNullOrEmpty(_apiKey))
        {
            logger.LogWarning("SMS ApiKey تنظیم نشده. ارسال به {Phone}: {Text}", phoneNumber, text);
            return (true, "SMS (simulated) — مقدار Sms:ApiKey را در appsettings.json وارد کنید");
        }

        try
        {
            // فقط ۱۰ رقم آخر شماره
            var receiverNumber = phoneNumber.Length >= 10
                ? phoneNumber[^10..]
                : phoneNumber;

            // جایگزینی فاصله‌های نیم‌فاصله
            var messageText = text.Replace((char)160, (char)32);

            var body = new
            {
                senderNumber = _senderNumber,
                messageBodies = new[] { messageText },
                recipientNumbers = new[] { receiverNumber }
            };

            using var client = new HttpClient();
            var request = new HttpRequestMessage(HttpMethod.Post, ApiUrl);
            request.Content = new StringContent(
                JsonSerializer.Serialize(body),
                Encoding.UTF8,
                "application/json");
            request.Headers.TryAddWithoutValidation("Authorization", _apiKey);

            var response = await client.SendAsync(request);
            var responseBody = await response.Content.ReadAsStringAsync();

            logger.LogInformation("SMS → {Phone} | Status:{Status} | Response:{Body}",
                phoneNumber, response.StatusCode, responseBody);

            if (!response.IsSuccessStatusCode)
                return (false, $"خطا ({(int)response.StatusCode}): {responseBody}");

            // بررسی StatusCode داخل response
            var result = JsonSerializer.Deserialize<PishgamResult>(responseBody,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (result is not null && result.StatusCode > 2)
                return (false, $"ارسال ناموفق (StatusCode={result.StatusCode}): {responseBody}");

            return (true, "SMS با موفقیت ارسال شد");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "خطا در ارسال SMS به {Phone}", phoneNumber);
            return (false, ex.Message);
        }
    }

    private class PishgamResult
    {
        public int StatusCode { get; set; }
    }
}
