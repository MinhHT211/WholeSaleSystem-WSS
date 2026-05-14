namespace Core.Jobs
{
    public class BusControlJob : BackgroundJob
    {
        #region "Properties"
        private readonly IBusControl _busControl;
        #endregion

        #region "Constructor method"
        public BusControlJob(IConfiguration configuration, ILogger<BusControlJob> logger, IBusControl busControl) : base(
            configuration,
            logger)
        { this._busControl = busControl ?? throw new ArgumentNullException(nameof(busControl)); }
        #endregion

        #region "Override methods"
        public override Task StartAsync(CancellationToken cancellationToken)
        {
            this._logger.LogInformation(string.Format("{0} has started", this.GetType().Name));

            return this._busControl.StartAsync(cancellationToken);
        }

        public override Task StopAsync(CancellationToken cancellationToken)
        {
            this._logger.LogInformation(string.Format("{0} has stopped working", this.GetType().Name));
            return this._busControl.StopAsync(cancellationToken);
        }
        #endregion
    }
}
