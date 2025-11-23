using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MIA_Lab4_4.Models
{
    public enum FoodType
    {
        Vegan, Vegetarian, Bad
    }
    [Flags]
    public enum Roles
    {
        None = 0,
        User = 1 << 0, // 1
        Manager = 1 << 1, // 2
        Admin = 1 << 2 // 4
    }
    public class User
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }
        [BsonElement("userName")]
        public string Name { get; set; }
        [BsonElement("userGroup")]
        public string Group { get; set; }

        public static implicit operator Task<object>(User? v)
        {
            throw new NotImplementedException();
        }
    }
    public class Food
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }
        [BsonElement("foodName")]
        public string Name { get; set; }
        [BsonElement("foodType")]
        public FoodType Type { get; set; }
        [BsonElement("foodCalories")]
        public int Calories { get; set; }
        [BsonElement("foodWeight")]
        public int Weight { get; set; }
    }
    public class Queue
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }
        [BsonElement("queueUID")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string UID { get; set; }
        [BsonElement("queueFID")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string FID { get; set; }
    }
    public class Profile
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("username")]
        public string Username { get; set; } = string.Empty;

        [BsonElement("email")]
        public string Email { get; set; } = string.Empty;

        [BsonElement("passwordHash")]
        public string Password { get; set; } = string.Empty;

        [BsonElement("profileRole")]
        public Roles Role { get; set; } = Roles.User;
        [BsonElement("refreshToken")]
        public string? RefreshToken { get; set; }

        [BsonElement("refreshTokenExpiryTime")]
        public DateTime? RefreshTokenExpiryTime { get; set; }
    }
}