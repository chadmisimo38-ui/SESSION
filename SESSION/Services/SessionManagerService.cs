using System.Text.Json;

namespace SESSION.Services
{
    public class SessionManagerService
    {
        public static T? getFromSession<T>(string sessionName, ISession session)
        {
            var json = session.GetString(sessionName);

            if (string.IsNullOrEmpty(json))
                return default;

            return JsonSerializer.Deserialize<T>(json);
        }
    }
}
