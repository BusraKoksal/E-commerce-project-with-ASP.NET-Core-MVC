using System.Text.Json;

public static class SessionExtension
{
    public static void SetJson<T>( this ISession session, string key, T value)
    {
        session.SetString(key, JsonSerializer.Serialize(value));
    }
     public static T? GetJson<T>( this ISession session, string key )
    {
        var data= session.GetString(key);
        return data != null ? JsonSerializer.Deserialize<T>(data) : default(T?);
    }
   /* public static void SetJson(this ISession session, string key,object value)
    {
        session.SetString(key, JsonSerializer.Serialize(value));

    }
     public static void SetObject<T>( this ISession session, string key, T value)
    {
        session.SetString(key, JsonSerializer.Serialize(value));
    }*/
   
}
