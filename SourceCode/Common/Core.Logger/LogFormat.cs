namespace CoreLogger
{
    public class LogFormat
    {
        public static string LogFormatWithScope(string category)
        {
            return "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff}] " +
                new Regex(@"\W+").Replace(category, string.Empty) +
                " {Level:u5} {SystemId} {ActorId} {RequestId} {ScopeInfo:j} {SubScopeInfo:j} {Message:j}{EscapedException}{NewLine}{Exception}";
        }
        public const string ScopeInfo = "ScopeInfo";
        public const string SubScopeInfo = "SubScopeInfo";
    }
}
