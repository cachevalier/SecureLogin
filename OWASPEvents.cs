namespace Objectware.SecureLoginService;

public static class OWASPEvents
{
    public static class Authn
    {
        public static string LoginSuccess(string username) => $"AUTHN_login_success:{username}";
        public static string LoginFail(string username) => $"AUTHN_login_fail:{username}";
    }
}