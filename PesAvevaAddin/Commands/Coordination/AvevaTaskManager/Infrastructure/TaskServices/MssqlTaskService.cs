using PesAvevaAddin.Commands.Coordination.AvevaTaskManager.Models;
using PesAvevaAddin.Common.Files.CredentialsFileServices;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace PesAvevaAddin.Commands.Coordination.AvevaTaskManager.Infrastructure.TaskServices
{
    public class MssqlTaskService : ITaskService
    {
        private readonly string _commandName;
        private readonly string _fileName;
        private readonly ICredentialsFileService _credentialsFileService;

        private const string ProcedureNoResult = "Процедура не вернула результат";
        private const string SuccessMessage = "Success";

        //входные параметры процедур
        private const string DescriptionInput = "@Description";
        private const string AvevaReferencePart1Input = "@AvevaReferencePart1";
        private const string AvevaReferencePart2Input = "@AvevaReferencePart2";
        private const string TaskIdInput = "@TaskID";

        //процедуры
        private const string CloseTaskProcedure = "dbo.CloseTask";
        private const string CreateTaskProcedure = "dbo.CreateTask";
        private const string GetTasksProcedure = "dbo.GetTasksProcedure";
        private const string OpenTaskProcedure = "dbo.OpenTask";

        //статус выполнения
        private const string MessageParameter = "Message";
        private const string StatusParameter = "Status";

        //поля таблицы заданий
        private const string TaskIdParameter = "TaskID";
        private const string DateCreateParameter = "DateCreate";
        private const string DateChangeParameter = "DateChange";
        private const string IsActiveParameter = "IsActive";
        private const string DescriptionParameter = "Description";
        private const string AvevaElementReferenceP1Parameter = "AvevaElementReferenceP1";
        private const string AvevaElementReferenceP2Parameter = "AvevaElementReferenceP2";

        public MssqlTaskService(string commandName, string fileName, ICredentialsFileService credentialsFileService) 
        {
            _commandName = commandName;
            _fileName = fileName;
            _credentialsFileService = credentialsFileService;
        }

        public bool CloseTask(ref TaskRowContainer task, out string message)
        {
            string connectionString;
            var result = _credentialsFileService.GetCredentials(_commandName, _fileName, out connectionString, out string credMessage);
            if (result != CredentialsResult.Success)
            {
                message = credMessage;
                return false;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using(SqlCommand command = new SqlCommand(CloseTaskProcedure, connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add(TaskIdInput, SqlDbType.Int).Value = task.TaskId;

                        using(SqlDataReader reader = command.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                message = ProcedureNoResult;
                                return false;
                            }

                            bool status = (bool)reader[StatusParameter];
                            string sqlMessage = (string)reader[MessageParameter];

                            if (!status)
                            {
                                message = sqlMessage;
                                return false;
                            }

                            task.DateChange = (DateTime)reader[DateChangeParameter];
                            task.IsActive = (bool)reader[IsActiveParameter];
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return false;
            }

            message = SuccessMessage;
            return true;
        }

        public bool CreateTask(TaskRowContainer newTask, out string message)
        {
            string connectionString;
            var result = _credentialsFileService.GetCredentials(_commandName, _fileName, out connectionString, out string credMessage);
            if (result != CredentialsResult.Success)
            {
                message = credMessage;
                return false;
            }


            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(CreateTaskProcedure, connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add(DescriptionInput, SqlDbType.NVarChar, -1).Value = newTask.Description;
                        command.Parameters.Add(AvevaReferencePart1Input, SqlDbType.Int).Value = newTask.ElementReference[0];
                        command.Parameters.Add(AvevaReferencePart2Input, SqlDbType.Int).Value = newTask.ElementReference[1];

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                message = ProcedureNoResult;
                                return false;
                            }

                            bool status = (bool)reader[StatusParameter];
                            string sqlMessage = (string)reader[MessageParameter];

                            if (!status)
                            {
                                message = sqlMessage;
                                return false;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return false;
            }

            message = SuccessMessage;
            return true;
        }

        public bool GetTasks(out List<TaskRowContainer> tasks, out string message)
        {
            string connectionString;
            var result = _credentialsFileService.GetCredentials(_commandName, _fileName, out connectionString, out string credMessage);
            if (result != CredentialsResult.Success)
            {
                tasks = new List<TaskRowContainer>();
                message = credMessage;
                return false;
            }

            tasks = new List<TaskRowContainer>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(GetTasksProcedure, connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                tasks.Add(new TaskRowContainer()
                                {
                                    TaskId = (int)reader[TaskIdParameter],
                                    DateCreate = (DateTime)reader[DateCreateParameter],
                                    DateChange = (DateTime)reader[DateChangeParameter],
                                    IsActive = (bool)reader[IsActiveParameter],
                                    Description = (string)reader[DescriptionParameter],
                                    ElementReference = new int[2] { (int)reader[AvevaElementReferenceP1Parameter], (int)reader[AvevaElementReferenceP2Parameter] }
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return false;
            }

            message = SuccessMessage;
            return true;
        }

        public bool OpenTask(ref TaskRowContainer task, out string message)
        {
            string connectionString;
            var result = _credentialsFileService.GetCredentials(_commandName, _fileName, out connectionString, out string credMessage);
            if (result != CredentialsResult.Success)
            {
                message = credMessage;
                return false;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(OpenTaskProcedure, connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add(TaskIdInput, SqlDbType.Int).Value = task.TaskId;

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                message = ProcedureNoResult;
                                return false;
                            }

                            bool status = (bool)reader[StatusParameter];
                            string sqlMessage = (string)reader[MessageParameter];

                            if (!status)
                            {
                                message = sqlMessage;
                                return false;
                            }

                            task.DateChange = (DateTime)reader[DateChangeParameter];
                            task.IsActive = (bool)reader[IsActiveParameter];
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return false;
            }

            message = SuccessMessage;
            return true;
        }
    }
}
