using System.Text.Json;

namespace MyWebStore.Extensions;

/// <summary>
/// Adds helper methods for storing and retrieving complex objects in session via JSON serialization.
/// </summary>
public static class SessionExtensions
{
    /// <summary>
    /// Serializes an object to JSON and saves it as a session string value.
    /// </summary>
    /// <typeparam name="T">Type of object to store.</typeparam>
    /// <param name="session">Current HTTP session.</param>
    /// <param name="key">Session key.</param>
    /// <param name="value">Object value to serialize.</param>
    public static void SetObject<T>(this ISession session, string key, T value)
    {
        string jsonValue = JsonSerializer.Serialize(value);// Serialize object to JSON string.
        session.SetString(key, jsonValue);// Store JSON string in session under specified key.
    }

    /// <summary>
    /// Reads a JSON value from session and deserializes it into the requested type.
    /// Returns default when key is missing or value is empty.
    /// </summary>
    /// <typeparam name="T">Target object type.</typeparam>
    /// <param name="session">Current HTTP session.</param>
    /// <param name="key">Session key.</param>
    /// <returns>Deserialized object or default value.</returns>
    public static T? GetObject<T>(this ISession session, string key)
    {
        string? jsonValue = session.GetString(key);// Retrieve JSON string from session by key.
        if (string.IsNullOrWhiteSpace(jsonValue))// If no value found or value is empty/whitespace, return default for type T.
        {
            return default;// Return default value (null for reference types, zero/false for value types).
        }
        return JsonSerializer.Deserialize<T>(jsonValue);// Deserialize JSON string to object of type T.

    }
}
