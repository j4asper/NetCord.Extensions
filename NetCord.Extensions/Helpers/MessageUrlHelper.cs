namespace J4asper.NetCord.Extensions.Helpers;

internal static class MessageUrlHelper
{
    internal static string GetMessageJumpUrl(ulong guildId, ulong channelId, ulong messageId)
    {
        return $"https://discord.com/channels/{guildId}/{channelId}/{messageId}";
    }
}