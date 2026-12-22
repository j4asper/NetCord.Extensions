using System.Net;
using NetCord.Rest;

namespace J4asper.NetCord.Extensions.Helpers;

internal static class RestExecutionHelper
{
    internal static async Task<T?> ExecuteAsync<T>(Func<Task<T>> action, bool throwOnNotFound = false) where T : class
    {
        try
        {
            return await action();
        }
        catch (RestException exception)
        {
            if (exception.StatusCode == HttpStatusCode.NotFound && !throwOnNotFound)
                return null;

            throw;
        }
    }

    internal static async Task<bool> ExecuteDeleteAsync(Func<Task> action)
    {
        try
        {
            await action();
            return true;
        }
        catch (RestException exception) when (exception.StatusCode == HttpStatusCode.NotFound)
        {
            return false;
        }
    }
}
