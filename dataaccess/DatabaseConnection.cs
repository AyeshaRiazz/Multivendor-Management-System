using MySql.Data.MySqlClient;

namespace MultiVendorSystem.DataAccess
{
    /// <summary>
    /// Manages MySQL database connections (singleton pattern).
    /// Demonstrates encapsulation: connection string is private.
    /// </summary>
    public sealed class DatabaseConnection
    {
        private static DatabaseConnection _instance;
        private static readonly object _lock = new object();

        // ── Encapsulation: connection string is private ──────────────────────
        private readonly string _connectionString;

        private DatabaseConnection()
        {
            _connectionString =
                "Server=localhost;" +//host.docker.internal;
                "Database=MultiVendorDB;" +
                "Uid=root;" +
                "Pwd=ayesha123;" +
                "Port=3306;";
        }
        // ── Singleton accessor ───────────────────────────────────────────────
        public static DatabaseConnection Instance
        {
            get
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new DatabaseConnection();
                    }
                    return _instance;
                }
            }
        }

        /// <summary>Opens and returns a new MySqlConnection.</summary>
        public MySqlConnection GetConnection()
        {
            var conn = new MySqlConnection(_connectionString);
            conn.Open();
            return conn;
        }
    }
}