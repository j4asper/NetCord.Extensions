using NetCord.Rest;
using static J4asper.NetCord.Extensions.Helpers.RestExecutionHelper;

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

    public static async Task<Webhook?> GetOrDefaultAsync(this WebhookClient webhookClient, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => webhookClient.GetAsync(properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<RestMessage?> GetMessageOrDefaultAsync(this WebhookClient webhookClient, ulong messageId, ulong? threadId = null, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => webhookClient.GetMessageAsync(messageId, threadId, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<bool> DeleteIfExistsAsync(this WebhookClient webhookClient, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteDeleteAsync(() => webhookClient.DeleteAsync(properties, cancellationToken));
    }

    public static async Task<bool> DeleteMessageIfExistsAsync(this WebhookClient webhookClient, ulong messageId, ulong? threadId = null, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteDeleteAsync(() => webhookClient.DeleteMessageAsync(messageId, threadId, properties, cancellationToken));
    }
}
