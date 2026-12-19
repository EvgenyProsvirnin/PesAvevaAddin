using System.Runtime.CompilerServices;

namespace PesAvevaAddin.Common.Logging.LoggingServices
{
    public interface ILoggingService
    {
        void Log(string message, LogLevel level = LogLevel.Info,
            [CallerMemberName] string memberName = null, [CallerFilePath] string filePath = null, [CallerLineNumber] int lineNumber = 0);
    }
}
