using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace OnlineStore
{
    // OWNER: Bernardo. Minimal version so the UI can run now.
    // He may replace it, keeping Query and InTransaction with the same signatures.
    public static class Db
    {
        // Change the server name on your own PC only (do not push that change).
        private const string ConnectionString = @"Server=.\SQLEXPRESS;Database=OnlineStoreDB;Integrated Security=True;TrustServerCertificate=True";

        public static SqlConnection Open()
        {
            var connection = new SqlConnection(ConnectionString);
            connection.Open();
            return connection;
        }

        public static DataTable Query(string sql, params SqlParameter[] parameters)
        {
            using var connection = Open();
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddRange(parameters);
            using var adapter = new SqlDataAdapter(command);
            var table = new DataTable();
            adapter.Fill(table);
            return table;
        }

        public static void InTransaction(Action<SqlConnection, SqlTransaction> work)
        {
            using var connection = Open();
            using var transaction = connection.BeginTransaction();
            try
            {
                work(connection, transaction);
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }
}
