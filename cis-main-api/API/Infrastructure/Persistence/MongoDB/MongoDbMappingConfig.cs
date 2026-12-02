using API.Domain.Entities;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Conventions;

namespace API.Infrastructure.Persistence.MongoDB;

public static class MongoDbMappingConfig
{
    public static void RegisterMappings()
    {
        var pack = new ConventionPack { new CamelCaseElementNameConvention() };
        ConventionRegistry.Register("camelCase", pack, t => true);

        if (BsonClassMap.IsClassMapRegistered(typeof(User))) return;

        BsonClassMap.RegisterClassMap<User>(cm =>
        {
            cm.AutoMap();
            cm.MapIdProperty(u => u.Id);

            cm.MapMember(u => u.Roles).SetElementName("userRoles");
            cm.UnmapProperty(u => u.Ideas);
            cm.UnmapProperty(u => u.Topics);
            cm.UnmapProperty(u => u.Votes);
        });

        BsonClassMap.RegisterClassMap<Role>(cm => cm.AutoMap());

        BsonClassMap.RegisterClassMap<Topic>(cm =>
        {
            cm.AutoMap();
            cm.MapIdProperty(t => t.Id);

            cm.UnmapProperty(t => t.Ideas);
        });

        BsonClassMap.RegisterClassMap<Idea>(cm =>
        {
            cm.AutoMap();
            cm.MapIdProperty(i => i.Id);

            cm.UnmapProperty(i => i.Topic);
            cm.UnmapProperty(i => i.User);
        });

        BsonClassMap.RegisterClassMap<Vote>(cm =>
        {
            cm.AutoMap();
            cm.UnmapProperty(v => v.Idea);
        });
    }
}