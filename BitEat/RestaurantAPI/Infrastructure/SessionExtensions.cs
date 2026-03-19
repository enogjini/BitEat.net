using System.Text.Json;
using Microsoft.AspNetCore.Http;

namespace RestaurantAPI.Infrastructure;

public static class SessionExtensions
{
    private const string CurrentUserKey = "CurrentUser";

    public static void SetCurrentUser(this ISession session, object? user)
    {
        if (user == null)
        {
            session.Remove(CurrentUserKey);
            return;
        }

        session.SetString(CurrentUserKey, JsonSerializer.Serialize(user));
    }

    public static T? GetCurrentUser<T>(this ISession session)
    {
        var value = session.GetString(CurrentUserKey);
        return value == null ? default : JsonSerializer.Deserialize<T>(value);
    }
}
