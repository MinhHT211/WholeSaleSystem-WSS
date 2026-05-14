namespace Common.Core.Authorization
{
    public static class TokenClaimUtils
    {
        public static string GetClaimValue(IHttpContextAccessor httpContextAccessor, params string[] claimTypes)
        {
            foreach (var claimType in claimTypes)
            {
                var claim = httpContextAccessor?.HttpContext?.User?.FindFirst(claimType);

                if (claim != null)
                    return claim.Value ?? string.Empty;
            }

            return string.Empty;
        }
    }
}
