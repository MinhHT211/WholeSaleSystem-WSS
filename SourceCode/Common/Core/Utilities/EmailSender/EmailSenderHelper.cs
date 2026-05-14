namespace Common.Core.Utilities.EmailSender
{
    public static class EmailSenderHelper
    {
        public static async Task SendEmailWithAttachmentAsync(
            string subject,
            string message,
            List<string> receivers,
            EmailSenderConfiguration senderConfig,
            string attachmentFilePath)
        {
            try
            {
                var fromAddress = new MailAddress(senderConfig.MailAddress, senderConfig.MailName);

                MailAddressCollection toAddresses = new MailAddressCollection();

                foreach (var receiver in receivers)
                {
                    toAddresses.Add(new MailAddress(receiver, string.Empty));
                }

                var smtp = new System.Net.Mail.SmtpClient
                {
                    Host = senderConfig.MailServer,
                    Port = senderConfig.MailPort,
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(fromAddress.Address, senderConfig.MailPassword)
                };

                System.Net.Mail.Attachment attachment;
                attachment = new System.Net.Mail.Attachment(attachmentFilePath);

                using (var messages = new MailMessage(fromAddress.Address, toAddresses.ToString())
                {
                    Subject = subject,
                    Body = message
                })
                {
                    messages.Attachments.Add(attachment);
                    smtp.Send(messages);
                }
            }
            catch (Exception ex)
            {
                // TODO: handle exception
                throw new InvalidOperationException(ex.Message);
            }

            await Task.CompletedTask;
        }

        public static async Task<bool> SendEmailAsync(
            string subject,
            string message,
            List<string> receivers,
            EmailSenderConfiguration senderConfig)
        {
            try
            {
                var fromAddress = new MailAddress(senderConfig.MailAddress, senderConfig.MailName);

                MailAddressCollection toAddresses = new MailAddressCollection();

                foreach (var receiver in receivers)
                {
                    toAddresses.Add(new MailAddress(receiver, string.Empty));
                }

                var smtp = new System.Net.Mail.SmtpClient
                {
                    Host = senderConfig.MailServer,
                    Port = senderConfig.MailPort,
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(fromAddress.Address, senderConfig.MailPassword),
                };

                using (var messages = new MailMessage(fromAddress.Address, toAddresses.ToString())
                {
                    Subject = subject,
                    Body = message
                })
                {
                    messages.IsBodyHtml = true;
                    smtp.Send(messages);
                }
            }
            catch (Exception ex)
            {
                // TODO: handle exception
                throw new InvalidOperationException(ex.Message, ex);
            }
            return true;
        }
    }
}
