using NetCord;
using NetCord.Rest;
using static J4asper.NetCord.Extensions.Helpers.RestExecutionHelper;

namespace J4asper.NetCord.Extensions.Extensions;

public static class RestClientExtensions
{
    public static async Task<Role?> GetGuildRoleOrDefaultAsync(this RestClient restClient, ulong guildId, ulong roleId, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => restClient.GetGuildRoleAsync(guildId, roleId, properties, cancellationToken), throwOnNotFound);
    }
    
    public static async Task<User?> GetUserOrDefaultAsync(this RestClient restClient, ulong userId, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => restClient.GetUserAsync(userId, properties, cancellationToken), throwOnNotFound);
    }
    
    public static async Task<RestGuild?> GetGuildOrDefaultAsync(this RestClient restClient, ulong guildId, bool withCounts = false, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => restClient.GetGuildAsync(guildId, withCounts, properties, cancellationToken), throwOnNotFound);
    }
    
    public static async Task<RestMessage?> GetMessageOrDefaultAsync(this RestClient restClient, ulong channelId, ulong messageId, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => restClient.GetMessageAsync(channelId, messageId, properties, cancellationToken), throwOnNotFound);
    }
    
    public static async Task<GuildUser?> GetGuildUserOrDefaultAsync(this RestClient restClient, ulong guildId, ulong userId, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => restClient.GetGuildUserAsync(guildId, userId, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<Channel?> GetChannelOrDefaultAsync(this RestClient restClient, ulong channelId, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => restClient.GetChannelAsync(channelId, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<AutoModerationRule?> GetAutoModerationRuleOrDefaultAsync(this RestClient restClient, ulong guildId, ulong autoModerationRuleId, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => restClient.GetAutoModerationRuleAsync(guildId, autoModerationRuleId, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<GuildEmoji?> GetGuildEmojiOrDefaultAsync(this RestClient restClient, ulong guildId, ulong emojiId, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => restClient.GetGuildEmojiAsync(guildId, emojiId, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<ApplicationEmoji?> GetApplicationEmojiOrDefaultAsync(this RestClient restClient, ulong applicationId, ulong emojiId, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => restClient.GetApplicationEmojiAsync(applicationId, emojiId, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<GuildPreview?> GetGuildPreviewOrDefaultAsync(this RestClient restClient, ulong guildId, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => restClient.GetGuildPreviewAsync(guildId, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<GuildBan?> GetGuildBanOrDefaultAsync(this RestClient restClient, ulong guildId, ulong userId, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => restClient.GetGuildBanAsync(guildId, userId, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<GuildWidgetSettings?> GetGuildWidgetSettingsOrDefaultAsync(this RestClient restClient, ulong guildId, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => restClient.GetGuildWidgetSettingsAsync(guildId, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<GuildWidget?> GetGuildWidgetOrDefaultAsync(this RestClient restClient, ulong guildId, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => restClient.GetGuildWidgetAsync(guildId, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<GuildVanityInvite?> GetGuildVanityInviteOrDefaultAsync(this RestClient restClient, ulong guildId, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => restClient.GetGuildVanityInviteAsync(guildId, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<GuildWelcomeScreen?> GetGuildWelcomeScreenOrDefaultAsync(this RestClient restClient, ulong guildId, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => restClient.GetGuildWelcomeScreenAsync(guildId, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<GuildOnboarding?> GetGuildOnboardingOrDefaultAsync(this RestClient restClient, ulong guildId, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => restClient.GetGuildOnboardingAsync(guildId, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<GuildScheduledEvent?> GetGuildScheduledEventOrDefaultAsync(this RestClient restClient, ulong guildId, ulong scheduledEventId, bool withUserCount = false, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => restClient.GetGuildScheduledEventAsync(guildId, scheduledEventId, withUserCount, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<GuildTemplate?> GetGuildTemplateOrDefaultAsync(this RestClient restClient, string templateCode, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => restClient.GetGuildTemplateAsync(templateCode, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<GuildSticker?> GetGuildStickerOrDefaultAsync(this RestClient restClient, ulong guildId, ulong stickerId, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => restClient.GetGuildStickerAsync(guildId, stickerId, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<ThreadUser?> GetGuildThreadUserOrDefaultAsync(this RestClient restClient, ulong threadId, ulong userId, bool withGuildUser = false, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => restClient.GetGuildThreadUserAsync(threadId, userId, withGuildUser, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<GuildUser?> GetCurrentUserGuildUserOrDefaultAsync(this RestClient restClient, ulong guildId, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => restClient.GetCurrentUserGuildUserAsync(guildId, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<global::NetCord.Gateway.VoiceState?> GetCurrentGuildUserVoiceStateOrDefaultAsync(this RestClient restClient, ulong guildId, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => restClient.GetCurrentGuildUserVoiceStateAsync(guildId, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<global::NetCord.Gateway.VoiceState?> GetGuildUserVoiceStateOrDefaultAsync(this RestClient restClient, ulong guildId, ulong userId, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => restClient.GetGuildUserVoiceStateAsync(guildId, userId, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<Application?> GetApplicationOrDefaultAsync(this RestClient restClient, ulong applicationId, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => restClient.GetApplicationAsync(applicationId, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<ApplicationCommand?> GetGlobalApplicationCommandOrDefaultAsync(this RestClient restClient, ulong applicationId, ulong commandId, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => restClient.GetGlobalApplicationCommandAsync(applicationId, commandId, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<GuildApplicationCommand?> GetGuildApplicationCommandOrDefaultAsync(this RestClient restClient, ulong applicationId, ulong guildId, ulong commandId, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => restClient.GetGuildApplicationCommandAsync(applicationId, guildId, commandId, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<ApplicationCommandGuildPermissions?> GetApplicationCommandGuildPermissionsOrDefaultAsync(this RestClient restClient, ulong applicationId, ulong guildId, ulong commandId, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => restClient.GetApplicationCommandGuildPermissionsAsync(applicationId, guildId, commandId, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<Entitlement?> GetEntitlementOrDefaultAsync(this RestClient restClient, ulong applicationId, ulong entitlementId, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => restClient.GetEntitlementAsync(applicationId, entitlementId, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<Subscription?> GetSkuSubscriptionOrDefaultAsync(this RestClient restClient, ulong skuId, ulong subscriptionId, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => restClient.GetSkuSubscriptionAsync(skuId, subscriptionId, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<RestMessage?> GetInteractionResponseOrDefaultAsync(this RestClient restClient, ulong applicationId, string interactionToken, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => restClient.GetInteractionResponseAsync(applicationId, interactionToken, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<RestMessage?> GetInteractionFollowupMessageOrDefaultAsync(this RestClient restClient, ulong applicationId, string interactionToken, ulong messageId, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => restClient.GetInteractionFollowupMessageAsync(applicationId, interactionToken, messageId, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<Webhook?> GetWebhookOrDefaultAsync(this RestClient restClient, ulong webhookId, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => restClient.GetWebhookAsync(webhookId, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<Webhook?> GetWebhookWithTokenOrDefaultAsync(this RestClient restClient, ulong webhookId, string webhookToken, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => restClient.GetWebhookWithTokenAsync(webhookId, webhookToken, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<RestMessage?> GetWebhookMessageOrDefaultAsync(this RestClient restClient, ulong webhookId, string webhookToken, ulong messageId, ulong? threadId = null, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => restClient.GetWebhookMessageAsync(webhookId, webhookToken, messageId, threadId, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<RestInvite?> GetInviteOrDefaultAsync(this RestClient restClient, string inviteCode, bool withCounts = false, bool withExpiration = false, ulong? guildScheduledEventId = null, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => restClient.GetInviteAsync(inviteCode, withCounts, withExpiration, guildScheduledEventId, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<InviteTargetUsersJobStatus?> GetInviteTargetUsersJobStatusOrDefaultAsync(this RestClient restClient, string inviteCode, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => restClient.GetInviteTargetUsersJobStatusAsync(inviteCode, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<StageInstance?> GetStageInstanceOrDefaultAsync(this RestClient restClient, ulong channelId, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => restClient.GetStageInstanceAsync(channelId, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<StandardSticker?> GetStickerOrDefaultAsync(this RestClient restClient, ulong stickerId, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => restClient.GetStickerAsync(stickerId, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<StickerPack?> GetStickerPackOrDefaultAsync(this RestClient restClient, ulong stickerPackId, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => restClient.GetStickerPackAsync(stickerPackId, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<bool> DeleteAutoModerationRuleIfExistsAsync(this RestClient restClient, ulong guildId, ulong autoModerationRuleId, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteDeleteAsync(() => restClient.DeleteAutoModerationRuleAsync(guildId, autoModerationRuleId, properties, cancellationToken));
    }

    public static async Task<bool> DeleteChannelIfExistsAsync(this RestClient restClient, ulong channelId, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteDeleteAsync(() => restClient.DeleteChannelAsync(channelId, properties, cancellationToken));
    }

    public static async Task<bool> DeleteCurrentUserMessageReactionIfExistsAsync(this RestClient restClient, ulong channelId, ulong messageId, ReactionEmojiProperties emoji, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteDeleteAsync(() => restClient.DeleteCurrentUserMessageReactionAsync(channelId, messageId, emoji, properties, cancellationToken));
    }

    public static async Task<bool> DeleteUserMessageReactionIfExistsAsync(this RestClient restClient, ulong channelId, ulong messageId, ReactionEmojiProperties emoji, ulong userId, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteDeleteAsync(() => restClient.DeleteUserMessageReactionAsync(channelId, messageId, emoji, userId, properties, cancellationToken));
    }

    public static async Task<bool> DeleteAllMessageReactionsIfExistsAsync(this RestClient restClient, ulong channelId, ulong messageId, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteDeleteAsync(() => restClient.DeleteAllMessageReactionsAsync(channelId, messageId, properties, cancellationToken));
    }

    public static async Task<bool> DeleteAllMessageReactionsForEmojiIfExistsAsync(this RestClient restClient, ulong channelId, ulong messageId, ReactionEmojiProperties emoji, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteDeleteAsync(() => restClient.DeleteAllMessageReactionsForEmojiAsync(channelId, messageId, emoji, properties, cancellationToken));
    }

    public static async Task<bool> DeleteMessageIfExistsAsync(this RestClient restClient, ulong channelId, ulong messageId, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteDeleteAsync(() => restClient.DeleteMessageAsync(channelId, messageId, properties, cancellationToken));
    }

    public static async Task<bool> DeleteMessagesIfExistsAsync(this RestClient restClient, ulong channelId, IEnumerable<ulong> messageIds, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteDeleteAsync(() => restClient.DeleteMessagesAsync(channelId, messageIds, properties, cancellationToken));
    }

    public static async Task<bool> DeleteGuildChannelPermissionIfExistsAsync(this RestClient restClient, ulong channelId, ulong overwriteId, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteDeleteAsync(() => restClient.DeleteGuildChannelPermissionAsync(channelId, overwriteId, properties, cancellationToken));
    }

    public static async Task<bool> DeleteGuildThreadUserIfExistsAsync(this RestClient restClient, ulong threadId, ulong userId, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteDeleteAsync(() => restClient.DeleteGuildThreadUserAsync(threadId, userId, properties, cancellationToken));
    }

    public static async Task<bool> DeleteGuildEmojiIfExistsAsync(this RestClient restClient, ulong guildId, ulong emojiId, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteDeleteAsync(() => restClient.DeleteGuildEmojiAsync(guildId, emojiId, properties, cancellationToken));
    }

    public static async Task<bool> DeleteApplicationEmojiIfExistsAsync(this RestClient restClient, ulong applicationId, ulong emojiId, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteDeleteAsync(() => restClient.DeleteApplicationEmojiAsync(applicationId, emojiId, properties, cancellationToken));
    }

    public static async Task<bool> DeleteGuildIfExistsAsync(this RestClient restClient, ulong guildId, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteDeleteAsync(() => restClient.DeleteGuildAsync(guildId, properties, cancellationToken));
    }

    public static async Task<bool> DeleteGuildRoleIfExistsAsync(this RestClient restClient, ulong guildId, ulong roleId, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteDeleteAsync(() => restClient.DeleteGuildRoleAsync(guildId, roleId, properties, cancellationToken));
    }

    public static async Task<bool> DeleteGuildIntegrationIfExistsAsync(this RestClient restClient, ulong guildId, ulong integrationId, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteDeleteAsync(() => restClient.DeleteGuildIntegrationAsync(guildId, integrationId, properties, cancellationToken));
    }

    public static async Task<bool> DeleteGuildScheduledEventIfExistsAsync(this RestClient restClient, ulong guildId, ulong scheduledEventId, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteDeleteAsync(() => restClient.DeleteGuildScheduledEventAsync(guildId, scheduledEventId, properties, cancellationToken));
    }

    public static async Task<bool> DeleteGuildTemplateIfExistsAsync(this RestClient restClient, ulong guildId, string templateCode, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteDeleteAsync(() => restClient.DeleteGuildTemplateAsync(guildId, templateCode, properties, cancellationToken));
    }

    public static async Task<bool> DeleteGlobalApplicationCommandIfExistsAsync(this RestClient restClient, ulong applicationId, ulong commandId, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteDeleteAsync(() => restClient.DeleteGlobalApplicationCommandAsync(applicationId, commandId, properties, cancellationToken));
    }

    public static async Task<bool> DeleteGuildApplicationCommandIfExistsAsync(this RestClient restClient, ulong applicationId, ulong guildId, ulong commandId, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteDeleteAsync(() => restClient.DeleteGuildApplicationCommandAsync(applicationId, guildId, commandId, properties, cancellationToken));
    }

    public static async Task<bool> DeleteInteractionResponseIfExistsAsync(this RestClient restClient, ulong applicationId, string interactionToken, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteDeleteAsync(() => restClient.DeleteInteractionResponseAsync(applicationId, interactionToken, properties, cancellationToken));
    }

    public static async Task<bool> DeleteInteractionFollowupMessageIfExistsAsync(this RestClient restClient, ulong applicationId, string interactionToken, ulong messageId, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteDeleteAsync(() => restClient.DeleteInteractionFollowupMessageAsync(applicationId, interactionToken, messageId, properties, cancellationToken));
    }

    public static async Task<bool> DeleteInviteIfExistsAsync(this RestClient restClient, string inviteCode, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteDeleteAsync(() => restClient.DeleteInviteAsync(inviteCode, properties, cancellationToken));
    }

    public static async Task<bool> DeleteTestEntitlementIfExistsAsync(this RestClient restClient, ulong applicationId, ulong entitlementId, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteDeleteAsync(() => restClient.DeleteTestEntitlementAsync(applicationId, entitlementId, properties, cancellationToken));
    }

    public static async Task<bool> DeleteStageInstanceIfExistsAsync(this RestClient restClient, ulong channelId, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteDeleteAsync(() => restClient.DeleteStageInstanceAsync(channelId, properties, cancellationToken));
    }

    public static async Task<bool> DeleteGuildStickerIfExistsAsync(this RestClient restClient, ulong guildId, ulong stickerId, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteDeleteAsync(() => restClient.DeleteGuildStickerAsync(guildId, stickerId, properties, cancellationToken));
    }

    public static async Task<bool> DeleteWebhookIfExistsAsync(this RestClient restClient, ulong webhookId, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteDeleteAsync(() => restClient.DeleteWebhookAsync(webhookId, properties, cancellationToken));
    }

    public static async Task<bool> DeleteWebhookWithTokenIfExistsAsync(this RestClient restClient, ulong webhookId, string webhookToken, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteDeleteAsync(() => restClient.DeleteWebhookWithTokenAsync(webhookId, webhookToken, properties, cancellationToken));
    }

    public static async Task<bool> DeleteWebhookMessageIfExistsAsync(this RestClient restClient, ulong webhookId, string webhookToken, ulong messageId, ulong? threadId = null, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteDeleteAsync(() => restClient.DeleteWebhookMessageAsync(webhookId, webhookToken, messageId, threadId, properties, cancellationToken));
    }
}