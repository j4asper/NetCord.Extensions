using NetCord.Rest;

namespace J4asper.NetCord.Extensions.Extensions;

public static class WebhookClientExtensions
{
    extension(WebhookClient)
    {
        public static WebhookClient FromUrl(string webhookUrl)
        {
            // https://discord.com/api/webhooks/{WebhookId}/{WebhookToken}
            var isolated = webhookUrl.Split("webhooks/").Last();

            var parts = isolated.Split('/');

            if (parts.Length != 2 || !ulong.TryParse(parts[0], out var webhookId) || parts[1] == string.Empty)
            {
                throw new FormatException("The value is not a Discord webhook URL.");
            }

            var webhookToken = parts[1];

            return new WebhookClient(webhookId, webhookToken);
        }
    }
}
