using Microsoft.Maui.Storage;

namespace TallerSemana2.Services;

public class AuthService
{
    private const string UserKey = "user_name";
    private const string PassKey = "user_pass";

    public bool IsRegistered() =>
        Preferences.ContainsKey(UserKey) && Preferences.ContainsKey(PassKey);

    public void Register(string user, string pass)
    {
        Preferences.Set(UserKey, user);
        Preferences.Set(PassKey, pass);
    }

    public bool Login(string user, string pass)
    {
        var u = Preferences.Get(UserKey, "");
        var p = Preferences.Get(PassKey, "");
        return !string.IsNullOrWhiteSpace(u) && !string.IsNullOrWhiteSpace(p)
               && user == u && pass == p;
    }

    public string CurrentUser() => Preferences.Get(UserKey, "");
}
