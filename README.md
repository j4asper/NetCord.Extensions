# J4asper.NetCord.Extensions

Small quality-of-life extensions for [NetCord](https://netcord.dev), the .NET library for Discord.

## Installation

```bash
dotnet add package J4asper.NetCord.Extensions
```

## What you get

### `...OrDefaultAsync`: fetch without try/catch

Variants of NetCord's `Get...Async` methods that return `null` when Discord responds with 404 Not Found.
Available on `RestClient`, `RestGuild`, `User`, `GuildUser`, `CurrentUser` and `WebhookClient`.

```csharp
var member = await restClient.GetGuildUserOrDefaultAsync(guildId, userId);

if (member is null)
{
    // Not found
}
```

Pass `throwOnNotFound: true` to get the exception instead.

### `...IfExistsAsync`: delete without try/catch

Variants of the `Delete...Async` methods on `RestClient`, `RestGuild` and `WebhookClient`.
They return `true` if the request succeeded and `false` on 404 Not Found.

```csharp
bool deleted = await restClient.DeleteMessageIfExistsAsync(channelId, messageId);

// Delete a webhook using only its URL
await WebhookClient.FromUrl(webhookUrl).DeleteIfExistsAsync();
```

Other errors, such as missing permissions or rate limits, are still thrown by both kinds of methods.

### Helpers

```csharp
// Create a webhook client from a webhook URL (throws FormatException if invalid)
var webhook = WebhookClient.FromUrl("https://discord.com/api/webhooks/{id}/{token}");

// Get the "jump to message" link
var url = message.GetJumpUrl(guildId);
```

```csharp
// Send a DM. Returns false if Discord does not allow messaging the user
bool sent = await user.TrySendDMAsync(new MessageProperties { Content = "Hello!" });

// Avatar URL, falling back to the default avatar. For a GuildUser the server avatar comes first
var avatarUrl = user.GetDisplayAvatarUrl();
```

### Component limits

`DiscordComponentLimits` contains Discord's
[component limits](https://docs.discord.com/developers/components/reference), grouped by component.

```csharp
if (title.Length > DiscordComponentLimits.Modal.TitleMaxLength)
    title = title[..DiscordComponentLimits.Modal.TitleMaxLength];
```

### Error codes

`DiscordErrorCodes` contains named constants for Discord's
[JSON error codes](https://docs.discord.com/developers/topics/opcodes-and-status-codes#json).

```csharp
catch (RestException e) when (e.Error?.Code == DiscordErrorCodes.UnknownMessage)
{
    // ...
}
```
