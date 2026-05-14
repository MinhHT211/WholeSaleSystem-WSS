namespace Core.Extensions
{
    public static class RabbitMQExtension
    {
        public static IRabbitMqBusFactoryConfigurator AddCustomHost(
            this IRabbitMqBusFactoryConfigurator busFactoryConfigurator,
            WebApplicationBuilder builder)
        {
            busFactoryConfigurator.Host(
                new Uri(builder.Configuration.GetValue("RabbitMQ_Uri", "rabbitmq://localhost:5672")),
                host =>
                {
                    host.Username(builder.Configuration.GetValue("RabbitMQ_Username", "guest"));
                    host.Password(builder.Configuration.GetValue("RabbitMQ_Password", "guest"));
                    host.Heartbeat(TimeSpan.FromSeconds(30));
                    host.RequestedConnectionTimeout(TimeSpan.FromSeconds(30));
                    host.PublisherConfirmation = true;
                });

            return busFactoryConfigurator;
        }
    }
}