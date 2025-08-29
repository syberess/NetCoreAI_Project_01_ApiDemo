using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace NetCoreAI_Project_01_ApiDemo.Entities
{
    [BsonIgnoreExtraElements] // Belgede fazladan alan gelirse hata vermez
    public class Customer
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }   // POST'ta Id göndermeyeceğin için ? yap

        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
    
    }
}
