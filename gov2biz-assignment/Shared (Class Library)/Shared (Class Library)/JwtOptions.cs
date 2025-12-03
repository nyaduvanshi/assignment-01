namespace Shared.Auth
{
    public static class JwtOptions
    {
        public const string Key = "VerySecretKeyChangeMe123!VerySecretKeyChangeMe123!VerySecretKeyChangeMe123!";
        public const string Issuer = "gov2biz";
        public const string Audience = "gov2biz-client";
        public const int ExpiryMinutes = 120;
    }
}
