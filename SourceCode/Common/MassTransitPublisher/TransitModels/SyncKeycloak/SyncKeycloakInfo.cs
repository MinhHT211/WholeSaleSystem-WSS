namespace MassTransitPublisher.TransitModels.SyncKeycloak
{
    public class SyncKeycloakInfo
    {
        public EnumSyncKeyCloakType SyncTypeId { get; set; }
        public SyncKeycloakAccountGroupInfo? SyncAccountGroupInfo { get; set; }
        public SyncKeycloakAccountInfo? SyncAccountInfo { get; set; }
        public SyncKeycloakChangePasswordInfo? SyncChangePasswordInfo { get; set; }
    }

    public class SyncKeycloakAccountGroupInfo
    {
        public long AccountGroupInfoId { get; set; }
        public string? GroupCode { get; set; }
        public bool IsDeleted { get; set; } = false;
        public List<int> RemovedSystemIds { get; set; } = new List<int>();
        public List<int> SystemAccessIds { get; set; } = new List<int>();
    }

    public class SyncKeycloakAccountInfo
    {
        public long AccountInfoId { get; set; }
        public string? UserName { get; set; }
        public string? Password { get; set; }
        public bool IsPasswordSet { get; set; }
        public bool IsDeleted { get; set; } = false;
        public List<int> RemovedAccountGroupInfoIds { get; set; } = new List<int>();
        public List<int> AccountGroupInfoIds { get; set; } = new List<int>();
    }

    public class SyncKeycloakChangePasswordInfo
    {
        public long AccountInfoId { get; set; }
        public string Username { get; set; }
        public string? NewPassword { get; set; }
    }
}
