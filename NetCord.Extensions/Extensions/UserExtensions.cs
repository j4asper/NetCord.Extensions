using NetCord;
using NetCord.Rest;
using static J4asper.NetCord.Extensions.Helpers.RestExecutionHelper;

namespace J4asper.NetCord.Extensions.Extensions;

public static class UserExtensions
{
    public static async Task<User?> GetOrDefaultAsync(this User user, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => user.GetAsync(properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<GuildUser?> GetOrDefaultAsync(this GuildUser guildUser, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => guildUser.GetAsync(properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<GuildUserInfo?> GetInfoOrDefaultAsync(this GuildUser guildUser, bool throwOnNotFound = false, RestRequestProperties? properties = null)
    {
        return await ExecuteAsync(() => guildUser.GetInfoAsync(properties), throwOnNotFound);
    }

    public static async Task<global::NetCord.Gateway.VoiceState?> GetVoiceStateOrDefaultAsync(this GuildUser guildUser, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => guildUser.GetVoiceStateAsync(properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<CurrentUser?> GetOrDefaultAsync(this CurrentUser currentUser, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => currentUser.GetAsync(properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<GuildUser?> GetGuildUserOrDefaultAsync(this CurrentUser currentUser, ulong guildId, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => currentUser.GetGuildUserAsync(guildId, properties, cancellationToken), throwOnNotFound);
    }

    public static async Task<ApplicationRoleConnection?> GetApplicationRoleConnectionOrDefaultAsync(this CurrentUser currentUser, ulong applicationId, bool throwOnNotFound = false, RestRequestProperties? properties = null, CancellationToken cancellationToken = default)
    {
        return await ExecuteAsync(() => currentUser.GetApplicationRoleConnectionAsync(applicationId, properties, cancellationToken), throwOnNotFound);
    }
}
