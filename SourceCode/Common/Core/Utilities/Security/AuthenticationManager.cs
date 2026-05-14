namespace Common.Core.Utilities.Security
{
    public class AuthenticationManager
    {
        public static string Issuer = "Leus Logistics Company Cooperate with Vietnam Informatics Technology Solution Joint Stock Company";
        public static string Audience = "leus";

        public static string ServerSigningPassword = "Leus Logistics Company Cooperate with Vietnam Informatics Technology Solution Joint Stock Company";
        public static int AccessTokenValidityInMinutes = 60 * 24;
        public static int RefreshTokenValidityInDays = 10;
    }
}
