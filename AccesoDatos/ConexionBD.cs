using System;
using Npgsql;
using DotNetEnv;

namespace AccesoDatos
{
    public static class ConexionBD
    {
        private static NpgsqlConnection connection;

        public static NpgsqlConnection GetConnection()
        {
            // Carga las variables del archivo .env
            Env.Load();

            string host = Environment.GetEnvironmentVariable("PG_HOST");
            string port = Environment.GetEnvironmentVariable("PG_PORT");
            string user = Environment.GetEnvironmentVariable("PG_USER");
            string password = Environment.GetEnvironmentVariable("PG_PASSWORD");
            string database = Environment.GetEnvironmentVariable("PG_DATABASE");

            if (string.IsNullOrEmpty(host))
                throw new Exception("⚠️ No se encontró la variable PG_HOST en el archivo .env");

            string connectionString = $"Host={host};Port={port};Username={user};Password={password};Database={database};";

            // Si la conexión no existe, se crea
            if (connection == null)
            {
                connection = new NpgsqlConnection(connectionString);
            }

            // Si está cerrada, se abre
            if (connection.State == System.Data.ConnectionState.Closed)
            {
                connection.Open();

                // Configura el esquema rentas
                using (var cmd = new NpgsqlCommand("SET search_path TO rentas, public;", connection))
                {
                    cmd.ExecuteNonQuery();
                }

                Console.WriteLine("✅ Conectado a PostgreSQL (esquema rentas)");
            }
            else if (connection.State == System.Data.ConnectionState.Open)
            {
                // Solo informa, no lanza error
                Console.WriteLine("ℹ️ Conexión ya abierta, reutilizando la existente.");
            }

            return connection;
        }
    }
}
