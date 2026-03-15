using MongoDB.Driver;

namespace MePhim_BE_MTKPM.Config.Database
{
    public class DatabaseConnection
    {
        private static Lazy<DatabaseConnection>? _instance;

        private readonly IMongoClient _client;
        private readonly IMongoDatabase _database;

        private DatabaseConnection(string connectionString, string databaseName)
        {
            _client = new MongoClient(connectionString);
            _database = _client.GetDatabase(databaseName);
            Console.WriteLine($"Connected to MongoDB: {databaseName}");
        }

        public static void Init(string connectionString, string databaseName)
        {
            _instance = new Lazy<DatabaseConnection>(() =>
                new DatabaseConnection(connectionString, databaseName));
        }

        public static DatabaseConnection Instance
        {
            get
            {
                if (_instance == null)
                    throw new InvalidOperationException("DatabaseConnection chưa được khởi tạo. Gọi Init() trước.");

                return _instance.Value;
            }
        }

        public IMongoDatabase Database => _database;
    }
}