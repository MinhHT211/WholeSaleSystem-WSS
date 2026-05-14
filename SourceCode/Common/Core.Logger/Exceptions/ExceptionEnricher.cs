namespace CoreLogger.Exceptions
{
    public class ExceptionEnricher : ILogEventEnricher
    {
        public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
        {
            if (logEvent.Exception == null)
            {
                return;
            }

            var logEventProperty = propertyFactory.CreateProperty(
                "EscapedException",
                " ||| EXCEPTION: " + logEvent.Exception.ToString().Replace("\r", "\\r").Replace("\n", "\\n"));
            logEvent.AddPropertyIfAbsent(logEventProperty);
        }
    }
}
