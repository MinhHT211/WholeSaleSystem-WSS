namespace AccountManagement.API.ServiceSetting
{
    public class AccountServiceConfig
    {
        public AccountRabbitMQEndpoint RabbitMQEndpoints { get; set; } = new();
    }
}
