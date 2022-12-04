using System.Net.Http;
using System.Text;
using System.Text.Json;
using Serilog;

namespace DevPulseBuddy.App.Integrations;

public class SlackWebhookPublisher
{
    private readonly HttpClient _http;

    public SlackWebhookPublisher()
    {
        _http = new HttpClient();
    }

    public async Task<bool> PostAsync(string webhookUrl, string text)
    {
        if (string.IsNullOrWhiteSpace(webhookUrl))
        {
            Log.Warning("Slack webhook URL is not configured");
            return false;
        }

        try
        {
            var payload = JsonSerializer.Serialize(new { text });
            var content = new StringContent(payload, Encoding.UTF8, "application/json");
            var response = await _http.PostAsync(webhookUrl, content);

            if (response.IsSuccessStatusCode)
            {
                Log.Information("Standup posted to Slack");
                return true;
            }

            Log.Warning("Slack post failed: {StatusCode}", response.StatusCode);
            return false;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error posting to Slack webhook");
            return false;
        }
    }
}
