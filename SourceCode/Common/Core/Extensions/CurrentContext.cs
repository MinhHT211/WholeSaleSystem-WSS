namespace Core.Extensions
{
    public interface ICurrentContext
    {
        bool IsReady { get; }
        string IpAddress { get; }
        string RequestId { get; }
        long AccountInfoId { get; }
        long AccountGroupInfoId { get; }
        int SystemId { get; }
        int RoleId { get; }
        long OrganizationInfoId { get; }
    }

    public class CurrentHttpContext : ICurrentContext
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly AppConfig _appConfig;

        public CurrentHttpContext(IHttpContextAccessor httpContextAccessor,
            IOptionsSnapshot<AppConfig> appConfig)
        {
            _httpContextAccessor = httpContextAccessor;
            _appConfig = appConfig.Value;

            _isReady = httpContextAccessor.HttpContext != null;
        }

        private bool _isReady;
        private int? _systemId;
        private long? _accountInfoId;
        private long? _accountGroupInfoId;
        private int? _roleId;
        private long? _organizationInfoId;
        private string _ipAddress;
        private string _requestId;

        public bool IsReady => _isReady;

        public int SystemId
        {
            get
            {
                if (!_isReady)
                {
                    throw new Exception("CurrentContext not ready!");
                }

                if (_systemId.HasValue)
                {
                    return _systemId.Value;
                }

                var systemIdStr = Common.Core.Authorization.TokenClaimUtils.GetClaimValue(_httpContextAccessor, CustomTokenClaims.SystemId);
                if (int.TryParse(systemIdStr, out var systemId))
                {
                    _systemId = systemId;
                    return systemId;
                }

                return 0;
            }
        }

        public long AccountInfoId
        {
            get
            {
                if (!_isReady)
                {
                    throw new Exception("CurrentContext not ready!");
                }

                if (_accountInfoId.HasValue)
                {
                    return _accountInfoId.Value;
                }

                var accountInfoIdStr = Common.Core.Authorization.TokenClaimUtils
                    .GetClaimValue(_httpContextAccessor, CustomTokenClaims.AccountInfoId);
                if (long.TryParse(accountInfoIdStr, out var accountInfoId))
                {
                    _accountInfoId = accountInfoId;
                    return accountInfoId;
                }

                return 0;
            }
        }

        public long AccountGroupInfoId
        {
            get
            {
                if (!_isReady)
                {
                    throw new Exception("CurrentContext not ready!");
                }

                if (_accountGroupInfoId.HasValue)
                {
                    return _accountGroupInfoId.Value;
                }

                var accountGroupInfoIdStr = Common.Core.Authorization.TokenClaimUtils
                    .GetClaimValue(_httpContextAccessor, CustomTokenClaims.AccountGroupInfoId);
                if (long.TryParse(accountGroupInfoIdStr, out var accountGroupInfoId))
                {
                    _accountGroupInfoId = accountGroupInfoId;
                    return accountGroupInfoId;
                }

                return 0;
            }
        }

        public int RoleId
        {
            get
            {
                if (!_isReady)
                    throw new Exception("CurrentContext not ready!");

                if (_roleId.HasValue)
                    return _roleId.Value;

                var roleIdStr = Common.Core.Authorization.TokenClaimUtils
                    .GetClaimValue(_httpContextAccessor, CustomTokenClaims.RoleId);
                if (int.TryParse(roleIdStr, out var roleId))
                {
                    _roleId = roleId;
                    return roleId;
                }

                return 0;
            }
        }

        public long OrganizationInfoId
        {
            get
            {
                if (!_isReady)
                    throw new Exception("CurrentContext not ready!");

                if (_organizationInfoId.HasValue)
                    return _organizationInfoId.Value;

                var organizationInfoIdStr = Common.Core.Authorization.TokenClaimUtils
                    .GetClaimValue(_httpContextAccessor, CustomTokenClaims.OrganizationInfoId);
                if (long.TryParse(organizationInfoIdStr, out var organizationInfoId))
                {
                    _organizationInfoId = organizationInfoId;
                    return organizationInfoId;
                }

                return 0;
            }
        }

        public string IpAddress
        {
            get
            {
                if (!_isReady)
                    throw new Exception("CurrentContext not ready!");

                if (!string.IsNullOrWhiteSpace(_ipAddress))
                    return _ipAddress;

                _ipAddress = _httpContextAccessor.GetRequestIP(_appConfig);

                return _ipAddress;
            }
        }

        public string RequestId
        {
            get
            {
                if (!_isReady)
                    throw new Exception("CurrentContext not ready!");

                _requestId = _httpContextAccessor.HttpContext.TraceIdentifier;

                return _requestId;
            }
        }
    }
}
