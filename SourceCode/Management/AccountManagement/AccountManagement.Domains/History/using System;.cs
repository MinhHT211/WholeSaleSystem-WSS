namespace AccountManagement.Domains.History
{
    [Table("AccountActivityHistory", Schema = "History")]
    public class AccountActivityHistory : BaseModel
    {
        [Key]
        public long AccountActivityHistoryId { get; set; }

        [ForeignKey("AccountInfo")]
        public long AccountInfoId { get; set; }

        public AccountInfo? AccountInfo { get; set; }

        public string Method { get; set; } = string.Empty;

        public string Request { get; set; } = string.Empty;

        public string Response { get; set; } = string.Empty;

        public string SourceIp { get; set; } = string.Empty;

        public string Activity { get; set; } = String.Empty;

        public string BindingModelJson { get; set; } = String.Empty;
    }
}

