using log4net;
using log4net.Config;

namespace LoggingBackEnd
{
    public class LoggerManager
    {
        private static readonly ILog _log = LogManager.GetLogger(typeof(LoggerManager));

        static LoggerManager()
        {
            var repository = LogManager.GetRepository(typeof(LoggerManager).Assembly);
            var configFile = new FileInfo(Path.Combine(AppContext.BaseDirectory, "log4net.config"));

            XmlConfigurator.Configure(repository, configFile);
        }

        public static void LogInfo(string message)
        {
            _log.Info(message);
        }

        public static void LogWarning(string message)
        {
            _log.Warn(message);
        }

        public static void LogError(string message)
        {
            _log.Error(message);
        }
    }
}