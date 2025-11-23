using MongoDB.Driver;

namespace MIA_Lab4_4.Driving;

public class MongoDBClient
{
	private static IMongoDatabase _db;
	private static MongoDBClient _instance;

    public static MongoDBClient Instance
	{
		get => _instance ?? new MongoDBClient();
	}

    private MongoDBClient()
	{
		try
		{
			var connectionString = "mongodb+srv://dechioyo_db_user:Wt3YlnbTxZDSFly9@miacluster.yksbz9j.mongodb.net/?appName=MiACluster"; // або URI від MongoDB Atlas
			var client = new MongoClient(connectionString);
			_db = client.GetDatabase("mydatabase");
		}
		catch(Exception){ throw new ArgumentException("З\'єднання до бази даних не було вдалим."); }
    }

	public IMongoCollection<T> GetCollection<T>(string name) => _db.GetCollection<T>(name);
}