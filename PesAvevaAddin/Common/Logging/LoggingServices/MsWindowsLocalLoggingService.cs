using System;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;

namespace PesAvevaAddin.Common.Logging.LoggingServices
{
    public class MsWindowsLocalLoggingService : ILoggingService
    {
        private const string RowSeparator = "\r\n";
        private const string RowSeparatorMessageReplace = "\\r\\n";
        private const string ColumnSeparator = "\t";
        private const string ColumnSeparatorMessageReplace = "\\t";

        private const string DefaultAddinDirectoryName = "PesAvevaAddin";
        private const string DefaultLogDirectoryName = "Logs";
        private const string DefaultLogExtension = "txt";
        private readonly string _appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        private readonly string _logFilePath;

        /// <summary>
        /// Создает сервис для логирования для текущего инструмента. При создании автоматически создается файл с логами
        /// </summary>
        public MsWindowsLocalLoggingService(string commandName)
        {
            var timestamp = DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss-fff", CultureInfo.InvariantCulture);
            string fileName = $"{commandName}_{timestamp}.{DefaultLogExtension}";
            string directory = Path.Combine(_appDataPath, DefaultAddinDirectoryName, DefaultLogDirectoryName);
            _logFilePath = Path.Combine(directory, fileName);

            Directory.CreateDirectory(directory);

            File.CreateText(_logFilePath).Dispose();
        }

        /// <summary>
        /// Записать лог в файл для логирования
        /// </summary>
        public void Log(string message, LogLevel level = LogLevel.Info, [CallerMemberName] string memberName = null,
            [CallerFilePath] string filePath = null, [CallerLineNumber] int lineNumber = 0)
        {
            message = message.Replace(RowSeparator, RowSeparatorMessageReplace).Replace(ColumnSeparator, ColumnSeparatorMessageReplace);

            var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture);
            var content = $"{timestamp} {ColumnSeparator} " +
                          $"{level} {ColumnSeparator} " +
                          $"{message} {ColumnSeparator} " +
                          $"{memberName} {ColumnSeparator} " +
                          $"{filePath} {ColumnSeparator} " +
                          $"{lineNumber}{RowSeparator}";

            File.AppendAllText(_logFilePath, content);
        }
    }
}
