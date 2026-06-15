namespace fourfit.Core.Auth.Contracts
{
    public static class AuthErrorCodes
    {
        public const string InvalidCredentials = "AUTH_INVALID_CREDENTIALS";
        public const string SessionInvalid = "AUTH_SESSION_INVALID";
        public const string NoMembership = "AUTH_NO_MEMBERSHIP";
        public const string NoContext = "AUTH_NO_CONTEXT";
        public const string ScopeForbidden = "AUTH_SCOPE_FORBIDDEN";
        public const string MagicLinkInvalid = "AUTH_MAGIC_LINK_INVALID";
        public const string MagicLinkExpired = "AUTH_MAGIC_LINK_EXPIRED";
    }
}
