using System.Data;
using Microsoft.Data.SqlClient;

namespace CinemaMicroOrm
{
    public static class Connection
    {
        private static readonly string ConnectionString =
            @"Server=localhost\SQLEXPRESS;Database=CinemaDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public static IDbConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}