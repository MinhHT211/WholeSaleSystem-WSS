using ProtoBuf;
using ProtoBuf.Meta;
using StackExchange.Redis;
using System.Collections;
using System.Collections.Concurrent;
using System.Reflection;

namespace RedisCache
{
    public static class ProtobufSerializer
    {
        private static ConcurrentDictionary<Type, bool> RegisteredTypes = new ConcurrentDictionary<Type, bool>();

        public static byte[] Serialize<T>(T data)
        {
            try
            {
                RegisterType(typeof(T));

                using (var stream = new MemoryStream())
                {
                    Serializer.Serialize(stream, data);
                    return stream.ToArray();
                }
            }
            catch
            {
                throw;
            }
        }

        public static T Deserialize<T>(RedisValue data)
        {
            try
            {
                RegisterType(typeof(T));

                using (var stream = new MemoryStream(data))
                {
                    return Serializer.Deserialize<T>(stream);
                }
            }
            catch
            {
                throw;
            }
        }

        private static void RegisterType(Type type)
        {
            Type registeringType;
            if (typeof(IEnumerable).IsAssignableFrom(type))
            {
                registeringType = type.GetGenericArguments()[0];
            }
            else
            {
                registeringType = type;
            }

            if (!RegisteredTypes.ContainsKey(registeringType))
            {
                RegisteredTypes.TryAdd(registeringType, true);

                RuntimeTypeModel.Default
                .Add(registeringType, false)
                .Add(registeringType.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance).Select(x => x.Name).ToArray());
            }
        }
    }
}
