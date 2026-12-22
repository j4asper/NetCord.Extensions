namespace J4asper.NetCord.Extensions.Constants;

// https://docs.discord.com/developers/topics/opcodes-and-status-codes#json
public static class DiscordErrorCodes
{
    /// <summary>General error (such as a malformed request body, amongst other things)</summary>
    public const int GeneralError = 0;

    /// <summary>Unknown account</summary>
    public const int UnknownAccount = 10001;

    /// <summary>Unknown application</summary>
    public const int UnknownApplication = 10002;

    /// <summary>Unknown channel</summary>
    public const int UnknownChannel = 10003;

    /// <summary>Unknown guild</summary>
    public const int UnknownGuild = 10004;

    /// <summary>Unknown integration</summary>
    public const int UnknownIntegration = 10005;

    /// <summary>Unknown invite</summary>
    public const int UnknownInvite = 10006;

    /// <summary>Unknown member</summary>
    public const int UnknownMember = 10007;

    /// <summary>Unknown message</summary>
    public const int UnknownMessage = 10008;

    /// <summary>Unknown permission overwrite</summary>
    public const int UnknownPermissionOverwrite = 10009;

    /// <summary>Unknown provider</summary>
    public const int UnknownProvider = 10010;

    /// <summary>Unknown role</summary>
    public const int UnknownRole = 10011;

    /// <summary>Unknown token</summary>
    public const int UnknownToken = 10012;

    /// <summary>Unknown user</summary>
    public const int UnknownUser = 10013;

    /// <summary>Unknown emoji</summary>
    public const int UnknownEmoji = 10014;

    /// <summary>Unknown webhook</summary>
    public const int UnknownWebhook = 10015;

    /// <summary>Unknown webhook service</summary>
    public const int UnknownWebhookService = 10016;

    /// <summary>Unknown session</summary>
    public const int UnknownSession = 10020;

    /// <summary>Unknown Asset</summary>
    public const int UnknownAsset = 10021;

    /// <summary>Unknown ban</summary>
    public const int UnknownBan = 10026;

    /// <summary>Unknown SKU</summary>
    public const int UnknownSku = 10027;

    /// <summary>Unknown Store Listing</summary>
    public const int UnknownStoreListing = 10028;

    /// <summary>Unknown entitlement</summary>
    public const int UnknownEntitlement = 10029;

    /// <summary>Unknown build</summary>
    public const int UnknownBuild = 10030;

    /// <summary>Unknown lobby</summary>
    public const int UnknownLobby = 10031;

    /// <summary>Unknown branch</summary>
    public const int UnknownBranch = 10032;

    /// <summary>Unknown store directory layout</summary>
    public const int UnknownStoreDirectoryLayout = 10033;

    /// <summary>Unknown redistributable</summary>
    public const int UnknownRedistributable = 10036;

    /// <summary>Unknown gift code</summary>
    public const int UnknownGiftCode = 10038;

    /// <summary>Unknown stream</summary>
    public const int UnknownStream = 10049;

    /// <summary>Unknown premium server subscribe cooldown</summary>
    public const int UnknownPremiumServerSubscribeCooldown = 10050;

    /// <summary>Unknown guild template</summary>
    public const int UnknownGuildTemplate = 10057;

    /// <summary>Unknown discoverable server category</summary>
    public const int UnknownDiscoverableServerCategory = 10059;

    /// <summary>Unknown sticker</summary>
    public const int UnknownSticker = 10060;

    /// <summary>Unknown sticker pack</summary>
    public const int UnknownStickerPack = 10061;

    /// <summary>Unknown interaction</summary>
    public const int UnknownInteraction = 10062;

    /// <summary>Unknown application command</summary>
    public const int UnknownApplicationCommand = 10063;

    /// <summary>Unknown voice state</summary>
    public const int UnknownVoiceState = 10065;

    /// <summary>Unknown application command permissions</summary>
    public const int UnknownApplicationCommandPermissions = 10066;

    /// <summary>Unknown Stage Instance</summary>
    public const int UnknownStageInstance = 10067;

    /// <summary>Unknown Guild Member Verification Form</summary>
    public const int UnknownGuildMemberVerificationForm = 10068;

    /// <summary>Unknown Guild Welcome Screen</summary>
    public const int UnknownGuildWelcomeScreen = 10069;

    /// <summary>Unknown Guild Scheduled Event</summary>
    public const int UnknownGuildScheduledEvent = 10070;

    /// <summary>Unknown Guild Scheduled Event User</summary>
    public const int UnknownGuildScheduledEventUser = 10071;

    /// <summary>Unknown Tag</summary>
    public const int UnknownTag = 10087;

    /// <summary>Unknown sound</summary>
    public const int UnknownSound = 10097;

    /// <summary>Unknown invite target users job (invite exists but has no target users)</summary>
    public const int UnknownInviteTargetUsersJob = 10124;

    /// <summary>Unknown invite target users (invite exists but has no target users)</summary>
    public const int UnknownInviteTargetUsers = 10129;

    /// <summary>Bots cannot use this endpoint</summary>
    public const int BotsCannotUseThisEndpoint = 20001;

    /// <summary>Only bots can use this endpoint</summary>
    public const int OnlyBotsCanUseThisEndpoint = 20002;

    /// <summary>Explicit content cannot be sent to the desired recipient(s)</summary>
    public const int ExplicitContentCannotBeSentToDesiredRecipients = 20009;

    /// <summary>You are not authorized to perform this action on this application</summary>
    public const int NotAuthorizedOnApplication = 20012;

    /// <summary>This action requires a premium subscription</summary>
    public const int RequiresPremiumSubscription = 20015;

    /// <summary>This action cannot be performed due to slowmode rate limit</summary>
    public const int SlowmodeRateLimit = 20016;

    /// <summary>Only the owner of this account can perform this action</summary>
    public const int OnlyAccountOwner = 20018;

    /// <summary>This message cannot be edited due to announcement rate limits</summary>
    public const int AnnouncementRateLimit = 20022;

    /// <summary>Under minimum age</summary>
    public const int UnderMinimumAge = 20024;

    /// <summary>The write action you are performing on the channel has hit the write rate limit</summary>
    public const int ChannelWriteRateLimit = 20028;

    /// <summary>The write action you are performing on the server has hit the write rate limit</summary>
    public const int ServerWriteRateLimit = 20029;

    /// <summary>Your Stage topic, server name, server description, or channel names contain words that are not allowed</summary>
    public const int DisallowedWordsInNameOrTopic = 20031;

    /// <summary>Guild premium subscription level too low</summary>
    public const int GuildPremiumLevelTooLow = 20035;

    /// <summary>Maximum number of guilds reached (100)</summary>
    public const int MaxGuildsReached = 30001;

    /// <summary>Maximum number of friends reached (1000)</summary>
    public const int MaxFriendsReached = 30002;

    /// <summary>Maximum number of pins reached for the channel (250)</summary>
    public const int MaxPinsReached = 30003;

    /// <summary>Maximum number of recipients reached (10)</summary>
    public const int MaxRecipientsReached = 30004;

    /// <summary>Maximum number of guild roles reached (250)</summary>
    public const int MaxGuildRolesReached = 30005;

    /// <summary>Maximum number of webhooks reached (15)</summary>
    public const int MaxWebhooksReached = 30007;

    /// <summary>Maximum number of emojis reached</summary>
    public const int MaxEmojisReached = 30008;

    /// <summary>Maximum number of reactions reached (20)</summary>
    public const int MaxReactionsReached = 30010;

    /// <summary>Maximum number of group DMs reached (10)</summary>
    public const int MaxGroupDmsReached = 30011;

    /// <summary>Maximum number of guild channels reached (500)</summary>
    public const int MaxGuildChannelsReached = 30013;

    /// <summary>Maximum number of attachments in a message reached (10)</summary>
    public const int MaxAttachmentsReached = 30015;

    /// <summary>Maximum number of invites reached (1000)</summary>
    public const int MaxInvitesReached = 30016;

    /// <summary>Maximum number of animated emojis reached</summary>
    public const int MaxAnimatedEmojisReached = 30018;

    /// <summary>Maximum number of server members reached</summary>
    public const int MaxServerMembersReached = 30019;

    /// <summary>Maximum number of server categories has been reached (5)</summary>
    public const int MaxServerCategoriesReached = 30030;

    /// <summary>Guild already has a template</summary>
    public const int GuildAlreadyHasTemplate = 30031;

    /// <summary>Maximum number of application commands reached</summary>
    public const int MaxApplicationCommandsReached = 30032;

    /// <summary>Maximum number of thread participants has been reached (1000)</summary>
    public const int MaxThreadParticipantsReached = 30033;

    /// <summary>Maximum number of daily application command creates has been reached (200)</summary>
    public const int MaxDailyApplicationCommandCreatesReached = 30034;

    /// <summary>Maximum number of bans for non-guild members have been exceeded</summary>
    public const int MaxNonGuildMemberBansExceeded = 30035;

    /// <summary>Maximum number of bans fetches has been reached</summary>
    public const int MaxBansFetchesReached = 30037;

    /// <summary>Maximum number of uncompleted guild scheduled events reached (100)</summary>
    public const int MaxUncompletedGuildScheduledEventsReached = 30038;

    /// <summary>Maximum number of stickers reached</summary>
    public const int MaxStickersReached = 30039;

    /// <summary>Maximum number of prune requests has been reached. Try again later</summary>
    public const int MaxPruneRequestsReached = 30040;

    /// <summary>Maximum number of guild widget settings updates has been reached. Try again later</summary>
    public const int MaxGuildWidgetSettingsUpdatesReached = 30042;

    /// <summary>Maximum number of soundboard sounds reached</summary>
    public const int MaxSoundboardSoundsReached = 30045;

    /// <summary>Maximum number of edits to messages older than 1 hour reached. Try again later</summary>
    public const int MaxOldMessageEditsReached = 30046;

    /// <summary>Maximum number of pinned threads in a forum channel has been reached</summary>
    public const int MaxPinnedForumThreadsReached = 30047;

    /// <summary>Maximum number of tags in a forum channel has been reached</summary>
    public const int MaxForumTagsReached = 30048;

    /// <summary>Bitrate is too high for channel of this type</summary>
    public const int BitrateTooHigh = 30052;

    /// <summary>Maximum number of premium emojis reached (25)</summary>
    public const int MaxPremiumEmojisReached = 30056;

    /// <summary>Maximum number of webhooks per guild reached (1000)</summary>
    public const int MaxWebhooksPerGuildReached = 30058;

    /// <summary>Maximum number of channel permission overwrites reached (1000)</summary>
    public const int MaxChannelPermissionOverwritesReached = 30060;

    /// <summary>The channels for this guild are too large</summary>
    public const int GuildChannelsTooLarge = 30061;

    /// <summary>Target users limit for this guild reached</summary>
    public const int TargetUsersLimitReached = 30084;

    /// <summary>Unauthorized. Provide a valid token and try again</summary>
    public const int Unauthorized = 40001;

    /// <summary>You need to verify your account in order to perform this action</summary>
    public const int AccountVerificationRequired = 40002;

    /// <summary>You are opening direct messages too fast</summary>
    public const int OpeningDirectMessagesTooFast = 40003;

    /// <summary>Send messages has been temporarily disabled</summary>
    public const int SendMessagesTemporarilyDisabled = 40004;

    /// <summary>Request entity too large. Try sending something smaller in size</summary>
    public const int RequestEntityTooLarge = 40005;

    /// <summary>This feature has been temporarily disabled server-side</summary>
    public const int FeatureTemporarilyDisabled = 40006;

    /// <summary>The user is banned from this guild</summary>
    public const int UserBannedFromGuild = 40007;

    /// <summary>Only one channel can have a parent_id modified at a time</summary>
    public const int SingleParentIdModificationOnly = 40009;

    /// <summary>Connection has been revoked</summary>
    public const int ConnectionRevoked = 40012;

    /// <summary>Only consumable SKUs can be consumed</summary>
    public const int OnlyConsumableSkusCanBeConsumed = 40018;

    /// <summary>You can only delete sandbox entitlements.</summary>
    public const int CanOnlyDeleteSandboxEntitlements = 40019;

    /// <summary>Target user is not connected to voice</summary>
    public const int TargetUserNotConnectedToVoice = 40032;

    /// <summary>This message has already been crossposted</summary>
    public const int MessageAlreadyCrossposted = 40033;

    /// <summary>An application command with that name already exists</summary>
    public const int ApplicationCommandAlreadyExists = 40041;

    /// <summary>Application interaction failed to send</summary>
    public const int ApplicationInteractionFailedToSend = 40043;

    /// <summary>Cannot send a message in a forum channel</summary>
    public const int CannotSendMessageInForumChannel = 40058;

    /// <summary>Interaction has already been acknowledged</summary>
    public const int InteractionAlreadyAcknowledged = 40060;

    /// <summary>Tag names must be unique</summary>
    public const int TagNamesMustBeUnique = 40061;

    /// <summary>Service resource is being rate limited</summary>
    public const int ServiceResourceRateLimited = 40062;

    /// <summary>There are no tags available that can be set by non-moderators</summary>
    public const int NoTagsAvailableForNonModerators = 40066;

    /// <summary>A tag is required to create a forum post in this channel</summary>
    public const int TagRequiredForForumPost = 40067;

    /// <summary>An entitlement has already been granted for this resource</summary>
    public const int EntitlementAlreadyGranted = 40074;

    /// <summary>This interaction has hit the maximum number of follow up messages</summary>
    public const int MaxFollowUpMessagesReached = 40094;

    /// <summary>Target users are already being processed for this invite</summary>
    public const int TargetUsersAlreadyProcessing = 40114;

    /// <summary>Target users file has not been processed</summary>
    public const int TargetUsersFileNotProcessed = 40115;

    /// <summary>Cloudflare is blocking your request. This can often be resolved by setting a proper User Agent</summary>
    public const int CloudflareBlockingRequest = 40333;

    /// <summary>Missing access</summary>
    public const int MissingAccess = 50001;

    /// <summary>Invalid account type</summary>
    public const int InvalidAccountType = 50002;

    /// <summary>Cannot execute action on a DM channel</summary>
    public const int CannotExecuteActionOnDmChannel = 50003;

    /// <summary>Guild widget disabled</summary>
    public const int GuildWidgetDisabled = 50004;

    /// <summary>Cannot edit a message authored by another user</summary>
    public const int CannotEditMessageByAnotherUser = 50005;

    /// <summary>Cannot send an empty message</summary>
    public const int CannotSendEmptyMessage = 50006;

    /// <summary>Cannot send messages to this user</summary>
    public const int CannotSendMessagesToUser = 50007;

    /// <summary>Cannot send messages in a non-text channel</summary>
    public const int CannotSendMessagesInNonTextChannel = 50008;

    /// <summary>Channel verification level is too high for you to gain access</summary>
    public const int ChannelVerificationLevelTooHigh = 50009;

    /// <summary>OAuth2 application does not have a bot</summary>
    public const int OAuth2AppHasNoBot = 50010;

    /// <summary>OAuth2 application limit reached</summary>
    public const int OAuth2AppLimitReached = 50011;

    /// <summary>Invalid OAuth2 state</summary>
    public const int InvalidOAuth2State = 50012;

    /// <summary>You lack permissions to perform that action</summary>
    public const int MissingPermissions = 50013;

    /// <summary>Invalid authentication token provided</summary>
    public const int InvalidAuthenticationToken = 50014;

    /// <summary>Note was too long</summary>
    public const int NoteTooLong = 50015;

    /// <summary>Provided too few or too many messages to delete. Must provide at least 2 and fewer than 100 messages to delete</summary>
    public const int InvalidBulkDeleteCount = 50016;

    /// <summary>Invalid MFA Level</summary>
    public const int InvalidMfaLevel = 50017;

    /// <summary>A message can only be pinned to the channel it was sent in</summary>
    public const int MessageCanOnlyBePinnedInOriginChannel = 50019;

    /// <summary>Invite code was either invalid or taken</summary>
    public const int InviteCodeInvalidOrTaken = 50020;

    /// <summary>Cannot execute action on a system message</summary>
    public const int CannotExecuteActionOnSystemMessage = 50021;

    /// <summary>Cannot execute action on this channel type</summary>
    public const int CannotExecuteActionOnChannelType = 50024;

    /// <summary>Invalid OAuth2 access token provided</summary>
    public const int InvalidOAuth2AccessToken = 50025;

    /// <summary>Missing required OAuth2 scope</summary>
    public const int MissingOAuth2Scope = 50026;

    /// <summary>Invalid webhook token provided</summary>
    public const int InvalidWebhookToken = 50027;

    /// <summary>Invalid role</summary>
    public const int InvalidRole = 50028;

    /// <summary>Invalid Recipient(s)</summary>
    public const int InvalidRecipients = 50033;

    /// <summary>A message provided was too old to bulk delete</summary>
    public const int MessageTooOldToBulkDelete = 50034;

    /// <summary>Invalid form body (returned for both application/json and multipart/form-data bodies), or invalid Content-Type provided</summary>
    public const int InvalidFormBody = 50035;

    /// <summary>An invite was accepted to a guild the application’s bot is not in</summary>
    public const int InviteAcceptedForGuildWithoutBot = 50036;

    /// <summary>Invalid Activity Action</summary>
    public const int InvalidActivityAction = 50039;

    /// <summary>Invalid API version provided</summary>
    public const int InvalidApiVersion = 50041;

    /// <summary>File uploaded exceeds the maximum size</summary>
    public const int UploadedFileTooLarge = 50045;

    /// <summary>Invalid file uploaded</summary>
    public const int InvalidFileUploaded = 50046;

    /// <summary>Cannot self-redeem this gift</summary>
    public const int CannotSelfRedeemGift = 50054;

    /// <summary>Invalid Guild</summary>
    public const int InvalidGuild = 50055;

    /// <summary>Invalid SKU</summary>
    public const int InvalidSku = 50057;

    /// <summary>Invalid request origin</summary>
    public const int InvalidRequestOrigin = 50067;

    /// <summary>Invalid message type</summary>
    public const int InvalidMessageType = 50068;

    /// <summary>Payment source required to redeem gift</summary>
    public const int PaymentSourceRequiredForGift = 50070;

    /// <summary>Cannot modify a system webhook</summary>
    public const int CannotModifySystemWebhook = 50073;

    /// <summary>Cannot delete a channel required for Community guilds</summary>
    public const int CannotDeleteCommunityRequiredChannel = 50074;

    /// <summary>Cannot edit stickers within a message</summary>
    public const int CannotEditStickersInMessage = 50080;

    /// <summary>Invalid sticker sent</summary>
    public const int InvalidStickerSent = 50081;

    /// <summary>Tried to perform an operation on an archived thread, such as editing a message or adding a user to the thread</summary>
    public const int ArchivedThreadOperation = 50083;

    /// <summary>Invalid thread notification settings</summary>
    public const int InvalidThreadNotificationSettings = 50084;

    /// <summary>before value is earlier than the thread creation date</summary>
    public const int BeforeValueEarlierThanThreadCreation = 50085;

    /// <summary>Community server channels must be text channels</summary>
    public const int CommunityChannelsMustBeText = 50086;

    /// <summary>The entity type of the event is different from the entity you are trying to start the event for</summary>
    public const int EventEntityTypeMismatch = 50091;

    /// <summary>This server is not available in your location</summary>
    public const int ServerNotAvailableInLocation = 50095;

    /// <summary>This server needs monetization enabled in order to perform this action</summary>
    public const int ServerNeedsMonetization = 50097;

    /// <summary>This server needs more boosts to perform this action</summary>
    public const int ServerNeedsMoreBoosts = 50101;

    /// <summary>The request body contains invalid JSON.</summary>
    public const int InvalidJson = 50109;

    /// <summary>The provided file is invalid.</summary>
    public const int InvalidFile = 50110;

    /// <summary>The provided file type is invalid.</summary>
    public const int InvalidFileType = 50123;

    /// <summary>The provided file duration exceeds maximum of 5.2 seconds.</summary>
    public const int FileDurationTooLong = 50124;

    /// <summary>Owner cannot be pending member</summary>
    public const int OwnerCannotBePendingMember = 50131;

    /// <summary>Ownership cannot be transferred to a bot user</summary>
    public const int CannotTransferOwnershipToBot = 50132;

    /// <summary>Failed to resize asset below the maximum size: 262144</summary>
    public const int AssetResizeFailed = 50138;

    /// <summary>Cannot mix subscription and non subscription roles for an emoji</summary>
    public const int CannotMixSubscriptionAndNonSubscriptionRoles = 50144;

    /// <summary>Cannot convert between premium emoji and normal emoji</summary>
    public const int CannotConvertEmojiType = 50145;

    /// <summary>Uploaded file not found.</summary>
    public const int UploadedFileNotFound = 50146;

    /// <summary>The specified emoji is invalid</summary>
    public const int InvalidEmoji = 50151;

    /// <summary>Voice messages do not support additional content.</summary>
    public const int VoiceMessageAdditionalContentNotSupported = 50159;

    /// <summary>Voice messages must have a single audio attachment.</summary>
    public const int VoiceMessageRequiresSingleAudioAttachment = 50160;

    /// <summary>Voice messages must have supporting metadata.</summary>
    public const int VoiceMessageMissingMetadata = 50161;

    /// <summary>Voice messages cannot be edited.</summary>
    public const int VoiceMessageCannotBeEdited = 50162;

    /// <summary>Cannot delete guild subscription integration</summary>
    public const int CannotDeleteGuildSubscriptionIntegration = 50163;

    /// <summary>Cannot send voice effect when user is server muted, deafened, or suppressed</summary>
    public const int CannotSendVoiceEffectWhenSuppressed = 50167;

    /// <summary>You cannot send voice messages in this channel.</summary>
    public const int CannotSendVoiceMessagesInChannel = 50173;

    /// <summary>The user account must first be verified</summary>
    public const int UserAccountMustBeVerified = 50178;

    /// <summary>The provided file does not have a valid duration.</summary>
    public const int InvalidFileDuration = 50192;

    /// <summary>Invite is expired.</summary>
    public const int InviteExpired = 50270;

    /// <summary>Cannot send messages to this user due to having no mutual guilds</summary>
    public const int NoMutualGuilds = 50278;

    /// <summary>You do not have permission to send this sticker.</summary>
    public const int NoPermissionToSendSticker = 50600;

    /// <summary>Two factor is required for this operation</summary>
    public const int TwoFactorRequired = 60003;

    /// <summary>No users with DiscordTag exist</summary>
    public const int NoUsersWithDiscordTag = 80004;

    /// <summary>Reaction was blocked</summary>
    public const int ReactionBlocked = 90001;

    /// <summary>User cannot use burst reactions</summary>
    public const int CannotUseBurstReactions = 90002;

    /// <summary>Index not yet available. Try again later</summary>
    public const int IndexNotYetAvailable = 110000;

    /// <summary>Application not yet available. Try again later</summary>
    public const int ApplicationNotYetAvailable = 110001;

    /// <summary>API resource is currently overloaded. Try again a little later</summary>
    public const int ApiResourceOverloaded = 130000;

    /// <summary>The Stage is already open</summary>
    public const int StageAlreadyOpen = 150006;

    /// <summary>Cannot reply without permission to read message history</summary>
    public const int CannotReplyWithoutReadHistory = 160002;

    /// <summary>A thread has already been created for this message</summary>
    public const int ThreadAlreadyCreatedForMessage = 160004;

    /// <summary>Thread is locked</summary>
    public const int ThreadLocked = 160005;

    /// <summary>Maximum number of active threads reached</summary>
    public const int MaxActiveThreadsReached = 160006;

    /// <summary>Maximum number of active announcement threads reached</summary>
    public const int MaxActiveAnnouncementThreadsReached = 160007;

    /// <summary>Cannot reference a message without permission to read message history</summary>
    public const int CannotReferenceWithoutReadHistory = 160009;

    /// <summary>NSFW channel message reference not allowed</summary>
    public const int NsfwMessageReferenceNotAllowed = 160010;

    /// <summary>You cannot forward a message whose content you cannot read</summary>
    public const int CannotForwardUnreadMessage = 160014;

    /// <summary>Invalid JSON for uploaded Lottie file</summary>
    public const int InvalidLottieJson = 170001;

    /// <summary>Uploaded Lotties cannot contain rasterized images such as PNG or JPEG</summary>
    public const int LottieContainsRasterizedImages = 170002;

    /// <summary>Sticker maximum framerate exceeded</summary>
    public const int StickerMaxFramerateExceeded = 170003;

    /// <summary>Sticker frame count exceeds maximum of 1000 frames</summary>
    public const int StickerMaxFrameCountExceeded = 170004;

    /// <summary>Lottie animation maximum dimensions exceeded</summary>
    public const int LottieMaxDimensionsExceeded = 170005;

    /// <summary>Sticker frame rate is either too small or too large</summary>
    public const int StickerFramerateOutOfRange = 170006;

    /// <summary>Sticker animation duration exceeds maximum of 5 seconds</summary>
    public const int StickerDurationTooLong = 170007;

    /// <summary>Cannot update a finished event</summary>
    public const int CannotUpdateFinishedEvent = 180000;

    /// <summary>Failed to create stage needed for stage event</summary>
    public const int FailedToCreateStageForEvent = 180002;

    /// <summary>Message was blocked by automatic moderation</summary>
    public const int MessageBlockedByAutoMod = 200000;

    /// <summary>Title was blocked by automatic moderation</summary>
    public const int TitleBlockedByAutoMod = 200001;

    /// <summary>Webhooks posted to forum channels must have a thread_name or thread_id</summary>
    public const int ForumWebhookRequiresThreadNameOrId = 220001;

    /// <summary>Webhooks posted to forum channels cannot have both a thread_name and thread_id</summary>
    public const int ForumWebhookCannotHaveBothThreadNameAndId = 220002;

    /// <summary>Webhooks can only create threads in forum channels</summary>
    public const int WebhooksCanOnlyCreateThreadsInForum = 220003;

    /// <summary>Webhook services cannot be used in forum channels</summary>
    public const int WebhookServicesNotAllowedInForum = 220004;

    /// <summary>Message blocked by harmful links filter</summary>
    public const int MessageBlockedByHarmfulLinksFilter = 240000;

    /// <summary>Access to joining new servers has been limited for the user</summary>
    public const int JoinGuildLimited = 340015;

    /// <summary>Cannot enable onboarding, requirements are not met</summary>
    public const int CannotEnableOnboarding = 350000;

    /// <summary>Cannot update onboarding while below requirements</summary>
    public const int CannotUpdateOnboarding = 350001;

    /// <summary>Access to file uploads has been limited for this guild</summary>
    public const int FileUploadsLimitedForGuild = 400001;

    /// <summary>Failed to ban users</summary>
    public const int FailedToBanUsers = 500000;

    /// <summary>Poll voting blocked</summary>
    public const int PollVotingBlocked = 520000;

    /// <summary>Poll expired</summary>
    public const int PollExpired = 520001;

    /// <summary>Invalid channel type for poll creation</summary>
    public const int InvalidChannelTypeForPoll = 520002;

    /// <summary>Cannot edit a poll message</summary>
    public const int CannotEditPollMessage = 520003;

    /// <summary>Cannot use an emoji included with the poll</summary>
    public const int CannotUsePollEmoji = 520004;

    /// <summary>Cannot expire a non-poll message</summary>
    public const int CannotExpireNonPollMessage = 520006;

    /// <summary>Your Discord application has not been granted the permission to use provisional accounts.</summary>
    public const int ProvisionalAccountsNotPermitted = 530000;

    /// <summary>The ID token JWT you have provided is expired. You will need to get another one issued from the identity provider.</summary>
    public const int IdTokenExpired = 530001;

    /// <summary>The issuer in the ID token JWT you have provided does not match what you have configured.</summary>
    public const int IdTokenIssuerMismatch = 530002;

    /// <summary>The audience in the ID token JWT you have provided does not match the audience you specified in your OIDC configuration. Either update your configuration or pass in an ID token that was issued to your application.</summary>
    public const int IdTokenAudienceMismatch = 530003;

    /// <summary>The ID token you provided was issued too long ago. Discord will not accept ID tokens issued beyond a week ago. You will need to get a new ID token issued from the identity provider.</summary>
    public const int IdTokenTooOld = 530004;

    /// <summary>Discord failed to generate a unique username within the allotted time. This is not a terminal error, and should resolve itself upon a retry.</summary>
    public const int UniqueUsernameGenerationFailed = 530006;

    /// <summary>Your client secret is invalid. Double check what you are sending or regenerate your client secret.</summary>
    public const int InvalidClientSecret = 530007;
}
