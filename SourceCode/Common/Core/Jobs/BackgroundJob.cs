using Common.Core.Jobs;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace Core.Jobs
{
    public class BackgroundJob : BaseJob
    {
        #region "Properties"
        protected int _taskDelay = 1000 * 60;
        protected int _warningTime = 1000 * 60 * 30;

        protected readonly IConfiguration _configuration;
        protected readonly ILogger _logger;
        #endregion

        #region "Constructor method"
        public BackgroundJob(IConfiguration configuration, ILogger logger)
        {
            this._configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
            this._logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }
        #endregion

        #region "Override methods"
        public override Task StartAsync(CancellationToken cancellationToken)
        {
            this._logger.LogInformation(string.Format("{0} has started", this.GetType().Name));

            return base.StartAsync(cancellationToken);
        }

        public override Task StopAsync(CancellationToken cancellationToken)
        {
            this._logger.LogInformation(string.Format("{0} has stopped working", this.GetType().Name));
            return base.StopAsync(cancellationToken);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            do
            {
                await Process();

                await Task.Delay(this._taskDelay, stoppingToken);
            }
            while (!stoppingToken.IsCancellationRequested);
        }

        protected override async Task Process() { await Task.CompletedTask; }

        public override void Dispose()
        {
            this._logger.LogInformation(string.Format("{0} is disposed", this.GetType().Name));

            base.Dispose();
        }
        #endregion
    }
}