using NetCord;
using NetCord.Rest;
using static J4asper.NetCord.Extensions.Helpers.RestExecutionHelper;

namespace J4asper.NetCord.Extensions.Extensions;

public static class GuildExtensions
{
    public static async Task<RestGuild?> GetOrDefaultAsync(this RestGuild guild, bool withCounts = false, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => guild.GetAsync(withCounts, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<AutoModerationRule?> GetAutoModerationRuleOrDefaultAsync(this RestGuild guild, ulong autoModerationRuleId, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => guild.GetAutoModerationRuleAsync(autoModerationRuleId, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<GuildEmoji?> GetEmojiOrDefaultAsync(this RestGuild guild, ulong emojiId, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => guild.GetEmojiAsync(emojiId, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<GuildPreview?> GetPreviewOrDefaultAsync(this RestGuild guild, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => guild.GetPreviewAsync(properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<GuildUser?> GetUserOrDefaultAsync(this RestGuild guild, ulong userId, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => guild.GetUserAsync(userId, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<GuildBan?> GetBanOrDefaultAsync(this RestGuild guild, ulong userId, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => guild.GetBanAsync(userId, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<Role?> GetRoleOrDefaultAsync(this RestGuild guild, ulong roleId, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => guild.GetRoleAsync(roleId, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<GuildWidgetSettings?> GetWidgetSettingsOrDefaultAsync(this RestGuild guild, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => guild.GetWidgetSettingsAsync(properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<GuildWidget?> GetWidgetOrDefaultAsync(this RestGuild guild, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => guild.GetWidgetAsync(properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<GuildVanityInvite?> GetVanityInviteOrDefaultAsync(this RestGuild guild, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => guild.GetVanityInviteAsync(properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<GuildWelcomeScreen?> GetWelcomeScreenOrDefaultAsync(this RestGuild guild, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => guild.GetWelcomeScreenAsync(properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<GuildOnboarding?> GetOnboardingOrDefaultAsync(this RestGuild guild, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => guild.GetOnboardingAsync(properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<GuildScheduledEvent?> GetScheduledEventOrDefaultAsync(this RestGuild guild, ulong scheduledEventId, bool withUserCount = false, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => guild.GetScheduledEventAsync(scheduledEventId, withUserCount, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<GuildApplicationCommand?> GetApplicationCommandOrDefaultAsync(this RestGuild guild, ulong applicationId, ulong commandId, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => guild.GetApplicationCommandAsync(applicationId, commandId, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<ApplicationCommandGuildPermissions?> GetApplicationCommandPermissionsOrDefaultAsync(this RestGuild guild, ulong applicationId, ulong commandId, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => guild.GetApplicationCommandPermissionsAsync(applicationId, commandId, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<GuildSticker?> GetStickerOrDefaultAsync(this RestGuild guild, ulong stickerId, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => guild.GetStickerAsync(stickerId, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<GuildUser?> GetCurrentUserGuildUserOrDefaultAsync(this RestGuild guild, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => guild.GetCurrentUserGuildUserAsync(properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<global::NetCord.Gateway.VoiceState?> GetCurrentUserVoiceStateOrDefaultAsync(this RestGuild guild, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => guild.GetCurrentUserVoiceStateAsync(properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<global::NetCord.Gateway.VoiceState?> GetUserVoiceStateOrDefaultAsync(this RestGuild guild, ulong userId, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => guild.GetUserVoiceStateAsync(userId, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<bool> DeleteIfExistsAsync(this RestGuild guild, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteDeleteAsync(() => guild.DeleteAsync(properties, cancellationToken));
    }

    public static async Task<bool> DeleteAutoModerationRuleIfExistsAsync(this RestGuild guild, ulong autoModerationRuleId, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteDeleteAsync(() => guild.DeleteAutoModerationRuleAsync(autoModerationRuleId, properties, cancellationToken));
    }

    public static async Task<bool> DeleteEmojiIfExistsAsync(this RestGuild guild, ulong emojiId, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteDeleteAsync(() => guild.DeleteEmojiAsync(emojiId, properties, cancellationToken));
    }

    public static async Task<bool> DeleteRoleIfExistsAsync(this RestGuild guild, ulong roleId, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteDeleteAsync(() => guild.DeleteRoleAsync(roleId, properties, cancellationToken));
    }

    public static async Task<bool> DeleteIntegrationIfExistsAsync(this RestGuild guild, ulong integrationId, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteDeleteAsync(() => guild.DeleteIntegrationAsync(integrationId, properties, cancellationToken));
    }

    public static async Task<bool> DeleteScheduledEventIfExistsAsync(this RestGuild guild, ulong scheduledEventId, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteDeleteAsync(() => guild.DeleteScheduledEventAsync(scheduledEventId, properties, cancellationToken));
    }

    public static async Task<bool> DeleteTemplateIfExistsAsync(this RestGuild guild, string templateCode, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteDeleteAsync(() => guild.DeleteTemplateAsync(templateCode, properties, cancellationToken));
    }

    public static async Task<bool> DeleteApplicationCommandIfExistsAsync(this RestGuild guild, ulong applicationId, ulong commandId, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteDeleteAsync(() => guild.DeleteApplicationCommandAsync(applicationId, commandId, properties, cancellationToken));
    }

    public static async Task<bool> DeleteStickerIfExistsAsync(this RestGuild guild, ulong stickerId, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteDeleteAsync(() => guild.DeleteStickerAsync(stickerId, properties, cancellationToken));
    }
}
