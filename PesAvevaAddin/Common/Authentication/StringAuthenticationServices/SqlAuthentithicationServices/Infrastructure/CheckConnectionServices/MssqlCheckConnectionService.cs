using System;
using System.Data;
using System.Data.SqlClient;

namespace PesAvevaAddin.Common.Authentication.StringAuthenticationServices.SqlAuthentithicationServices.Infrastructure.CheckConnectionServices
{
    public class MssqlCheckConnectionService : ICheckConnectionService
    {
        private const string _successMessage = "Success";

        public bool CheckConnection(string connectionString, out string message)
        {
			try
			{
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = connection.CreateCommand())
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "sp_executesql";
                        command.Parameters.Add(
                            new SqlParameter("@stmt", SqlDbType.NVarChar)
                            {
                                Value = "SELECT 1"
                            });

                        command.ExecuteScalar();
                    }
                }

                message = _successMessage;
                return true;
			}
			catch (Exception ex)
			{
                message = ex.Message;
                return false;
			}
        }
    }
}
