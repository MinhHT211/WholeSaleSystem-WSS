namespace CoreLogger
{
    public class SerilogTypedLogger : Microsoft.Extensions.Logging.ILogger
    {
        Microsoft.Extensions.Logging.ILogger _logger;

        public SerilogTypedLogger(Serilog.ILogger logger)
        {
            using (var logfactory = new SerilogLoggerFactory(logger))
                _logger = logfactory.CreateLogger("Serilog");
        }

        IDisposable Microsoft.Extensions.Logging.ILogger.BeginScope<TState>(TState state) =>
            _logger.BeginScope<TState>(state);

        bool Microsoft.Extensions.Logging.ILogger.IsEnabled(LogLevel logLevel) =>
            _logger.IsEnabled(logLevel);

        void Microsoft.Extensions.Logging.ILogger.Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter) =>
            _logger.Log<TState>(logLevel, eventId, state, exception, formatter);
    }
}
