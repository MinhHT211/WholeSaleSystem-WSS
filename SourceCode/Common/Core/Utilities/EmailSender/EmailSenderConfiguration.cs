namespace Common.Core.Utilities.EmailSender
{
    public class EmailSenderConfiguration
    {
        public string MailServer { get; set; } = string.Empty;

        public int MailPort { get; set; }

        public string MailName { get; set; } = string.Empty;

        public string MailAddress { get; set; } = string.Empty;

        public string MailPassword { get; set; } = string.Empty;

        public int MailSendingInterval { get; set; }
    }
}
