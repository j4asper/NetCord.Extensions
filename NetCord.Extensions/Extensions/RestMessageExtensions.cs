using J4asper.NetCord.Extensions.Helpers;
using NetCord.Rest;

namespace J4asper.NetCord.Extensions.Extensions;

public static class RestMessageExtensions
{
    public static string GetJumpUrl(this RestMessage restMessage, ulong guildId)
    {
        return MessageUrlHelper.GetMessageJumpUrl(guildId, restMessage.ChannelId, restMessage.Id);
    }
}