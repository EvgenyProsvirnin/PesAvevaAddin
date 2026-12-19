using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace PesAvevaAddin.Common.Files.CredentialsFileServices
{
    public class MsWindowsCredentialsFileService : ICredentialsFileService
    {
        private readonly byte[] _entropy = Encoding.UTF8.GetBytes("PesAvevaAddin");

        private const string DefaultAddinDirectoryName = "PesAvevaAddin";
        private const string DefaultCredentialsDirectoryName = "Credentials";
        private const string DefaultCredentialsExtension = "dat";
        private readonly string _appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

        private const string SuccessMessage = "Success";
        private const string CredentialsNotFoundMessage = "Директория/файл авторизации не найден";
        private const string InvalidFileNameMessage = "Некорректное имя директории/файла";
        private const string ContentNullOrEmptyMessage = "Содержимое файла авторизации не содержит информации";
        private const string CredentialExistErrorMessage = "Файл авторизации с таким именем уже существует";

        private readonly HashSet<string> _reservedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "CON", "PRN", "AUX", "NUL",
            "COM1", "COM2", "COM3", "COM4", "COM5",
            "COM6", "COM7", "COM8", "COM9",
            "LPT1", "LPT2", "LPT3", "LPT4", "LPT5",
            "LPT6", "LPT7", "LPT8", "LPT9"
        };

        /// <summary>
        /// Возвращает названия файлов авторизации для текущего инструмента
        /// </summary>
        public CredentialsResult GetCredentialFileNames(string commandName, out List<string> results, out string message)
        {
            results = new List<string>();
            try
            {
                if (!CheckFileName(commandName))
                {
                    message = InvalidFileNameMessage;
                    return CredentialsResult.InvalidFileName;
                }

                var directoryPath = GetCommandCredentialDirectory(commandName);
                if (!Directory.Exists(directoryPath))
                {
                    message = CredentialsNotFoundMessage;
                    return CredentialsResult.NotFound;
                }

                var files = Directory.GetFiles(directoryPath).
                    Where(elem => elem.EndsWith($".{DefaultCredentialsExtension}", StringComparison.OrdinalIgnoreCase));

                results = files.Select(elem => Path.GetFileNameWithoutExtension(elem)).ToList();
                message = SuccessMessage;
                return CredentialsResult.Success;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return CredentialsResult.Error;
            }
        }

        /// <summary>
        /// Возвращает содержимое файла авторизации для текущего инструмента по имени файла авторизации
        /// </summary>
        public CredentialsResult GetCredentials(string commandName, string fileName, out string result, out string message)
        {
            result = null;
            try
            {
                if (!CheckFileName(commandName) || !CheckFileName(fileName))
                {
                    message = InvalidFileNameMessage;
                    return CredentialsResult.InvalidFileName;
                }

                var directoryPath = GetCommandCredentialDirectory(commandName);
                var filePath = GetCredentialFilePath(directoryPath, fileName);

                if (!File.Exists(filePath))
                {
                    message = CredentialsNotFoundMessage;
                    return CredentialsResult.NotFound;
                }

                var encryptedData = File.ReadAllBytes(filePath);
                var decryptedData = ProtectedData.Unprotect(encryptedData, _entropy, DataProtectionScope.CurrentUser);

                result = Encoding.UTF8.GetString(decryptedData);
                message = SuccessMessage;
                return CredentialsResult.Success;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return CredentialsResult.Error;
            }
        }

        /// <summary>
        /// Записывает файл авторизации для текущего инструмента
        /// </summary>
        public CredentialsResult WriteCredentials(string commandName, string fileName, string content, out string message)
        {
            try
            {
                if (!CheckFileName(commandName) || !CheckFileName(fileName))
                {
                    message = InvalidFileNameMessage;
                    return CredentialsResult.InvalidFileName;
                }

                if (string.IsNullOrEmpty(content))
                {
                    message = ContentNullOrEmptyMessage;
                    return CredentialsResult.ContentNullOrEmpty;
                }

                var directoryPath = GetCommandCredentialDirectory(commandName);

                Directory.CreateDirectory(directoryPath);

                var filePath = GetCredentialFilePath(directoryPath, fileName);

                if (File.Exists(filePath))
                {
                    message = CredentialExistErrorMessage;
                    return CredentialsResult.CredentialExist;
                }

                var plainData = Encoding.UTF8.GetBytes(content);
                var encryptedData = ProtectedData.Protect(plainData, _entropy, DataProtectionScope.CurrentUser);

                File.WriteAllBytes(filePath, encryptedData);

                message = SuccessMessage;
                return CredentialsResult.Success;

            }
            catch (Exception ex)
            {
                message = ex.Message;
                return CredentialsResult.Error;
            }
        }

        /// <summary>
        /// Удаляет файл авторизации для текущего инструмента
        /// </summary>
        public CredentialsResult RemoveCredential(string commandName, string fileName, out string message)
        {
            try
            {
                if (!CheckFileName(commandName) || !CheckFileName(fileName))
                {
                    message = InvalidFileNameMessage;
                    return CredentialsResult.InvalidFileName;
                }

                var directoryPath = GetCommandCredentialDirectory(commandName);
                var filePath = GetCredentialFilePath(directoryPath, fileName);
                if (!File.Exists(filePath))
                {
                    message = SuccessMessage;
                    return CredentialsResult.Success;
                }

                File.Delete(filePath);

                message = SuccessMessage;
                return CredentialsResult.Success;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return CredentialsResult.Error;
            }
        }

        private bool CheckFileName(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return false;

            char[] invalidChars = Path.GetInvalidFileNameChars();
            if (fileName.IndexOfAny(invalidChars) >= 0)
                return false;

            if (fileName.EndsWith(".") || fileName.EndsWith(" "))
                return false;

            if (_reservedNames.Contains(fileName))
                return false;

            return true;
        }

        private string GetCommandCredentialDirectory(string commandName)
        {
            return Path.Combine(_appDataPath, DefaultAddinDirectoryName, DefaultCredentialsDirectoryName, commandName);
        }

        private string GetCredentialFilePath(string directoryPath, string fileName)
        {
            return Path.Combine(directoryPath, $"{fileName}.{DefaultCredentialsExtension}");
        }
    }
}
