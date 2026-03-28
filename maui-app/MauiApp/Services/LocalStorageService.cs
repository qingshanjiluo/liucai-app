using Microsoft.Maui.Storage;
using System.Text.Json;

namespace MauiApp.Services;

public interface ILocalStorageService
{
    // 用户数据
    void SaveUserProfile(UserProfile profile);
    UserProfile LoadUserProfile();
    void ClearUserProfile();
    
    // 设置
    void SaveSetting<T>(string key, T value);
    T LoadSetting<T>(string key, T defaultValue = default);
    void ClearSetting(string key);
    void ClearAllSettings();
    
    // 缓存
    void SaveCache<T>(string key, T value, TimeSpan? expiration = null);
    T LoadCache<T>(string key, T defaultValue = default);
    bool HasCache(string key);
    void RemoveCache(string key);
    void ClearAllCache();
    
    // 收藏数据
    void SaveFavorites(List<string> favoriteIds);
    List<string> LoadFavorites();
    
    // 聊天记录
    void SaveChatHistory(string chatId, List<ChatMessage> messages);
    List<ChatMessage> LoadChatHistory(string chatId);
    void ClearChatHistory(string chatId);
}

public class LocalStorageService : ILocalStorageService
{
    private const string UserProfileKey = "user_profile";
    private const string FavoritesKey = "user_favorites";
    private const string SettingsPrefix = "setting_";
    private const string CachePrefix = "cache_";
    private const string ChatHistoryPrefix = "chat_";
    
    public void SaveUserProfile(UserProfile profile)
    {
        var json = JsonSerializer.Serialize(profile);
        Preferences.Set(UserProfileKey, json);
    }
    
    public UserProfile LoadUserProfile()
    {
        var json = Preferences.Get(UserProfileKey, string.Empty);
        if (string.IsNullOrWhiteSpace(json))
            return new UserProfile();
        
        try
        {
            return JsonSerializer.Deserialize<UserProfile>(json) ?? new UserProfile();
        }
        catch
        {
            return new UserProfile();
        }
    }
    
    public void ClearUserProfile()
    {
        Preferences.Remove(UserProfileKey);
    }
    
    public void SaveSetting<T>(string key, T value)
    {
        var fullKey = SettingsPrefix + key;
        if (value == null)
        {
            Preferences.Remove(fullKey);
            return;
        }
        
        if (typeof(T) == typeof(string))
        {
            Preferences.Set(fullKey, value as string);
        }
        else if (typeof(T) == typeof(int))
        {
            Preferences.Set(fullKey, (int)(object)value);
        }
        else if (typeof(T) == typeof(bool))
        {
            Preferences.Set(fullKey, (bool)(object)value);
        }
        else if (typeof(T) == typeof(double))
        {
            Preferences.Set(fullKey, (double)(object)value);
        }
        else if (typeof(T) == typeof(float))
        {
            Preferences.Set(fullKey, (float)(object)value);
        }
        else if (typeof(T) == typeof(long))
        {
            Preferences.Set(fullKey, (long)(object)value);
        }
        else
        {
            // 对于复杂类型，使用 JSON 序列化
            var json = JsonSerializer.Serialize(value);
            Preferences.Set(fullKey, json);
        }
    }
    
    public T LoadSetting<T>(string key, T defaultValue = default)
    {
        var fullKey = SettingsPrefix + key;
        
        if (!Preferences.ContainsKey(fullKey))
            return defaultValue;
        
        if (typeof(T) == typeof(string))
        {
            return (T)(object)Preferences.Get(fullKey, defaultValue as string);
        }
        else if (typeof(T) == typeof(int))
        {
            var intDefault = defaultValue is int i ? i : 0;
            return (T)(object)Preferences.Get(fullKey, intDefault);
        }
        else if (typeof(T) == typeof(bool))
        {
            var boolDefault = defaultValue is bool b ? b : false;
            return (T)(object)Preferences.Get(fullKey, boolDefault);
        }
        else if (typeof(T) == typeof(double))
        {
            var doubleDefault = defaultValue is double d ? d : 0.0;
            return (T)(object)Preferences.Get(fullKey, doubleDefault);
        }
        else if (typeof(T) == typeof(float))
        {
            var floatDefault = defaultValue is float f ? f : 0f;
            return (T)(object)Preferences.Get(fullKey, floatDefault);
        }
        else if (typeof(T) == typeof(long))
        {
            var longDefault = defaultValue is long l ? l : 0L;
            return (T)(object)Preferences.Get(fullKey, longDefault);
        }
        else
        {
            // 对于复杂类型，使用 JSON 反序列化
            var json = Preferences.Get(fullKey, string.Empty);
            if (string.IsNullOrWhiteSpace(json))
                return defaultValue;
            
            try
            {
                return JsonSerializer.Deserialize<T>(json) ?? defaultValue;
            }
            catch
            {
                return defaultValue;
            }
        }
    }
    
    public void ClearSetting(string key)
    {
        var fullKey = SettingsPrefix + key;
        Preferences.Remove(fullKey);
    }
    
    public void ClearAllSettings()
    {
        // 在 MAUI 中，Preferences 没有直接获取所有键的方法
        // 我们可以维护一个已知设置键的列表，或者使用其他方法
        // 这里我们暂时不实现清除所有设置的功能
        // 在实际应用中，可以考虑使用 SecureStorage 或文件存储
    }
    
    public void SaveCache<T>(string key, T value, TimeSpan? expiration = null)
    {
        var fullKey = CachePrefix + key;
        var cacheItem = new CacheItem<T>
        {
            Value = value,
            ExpirationTime = expiration.HasValue ? DateTime.UtcNow.Add(expiration.Value) : null
        };
        
        var json = JsonSerializer.Serialize(cacheItem);
        Preferences.Set(fullKey, json);
    }
    
    public T LoadCache<T>(string key, T defaultValue = default)
    {
        var fullKey = CachePrefix + key;
        
        if (!Preferences.ContainsKey(fullKey))
            return defaultValue;
        
        var json = Preferences.Get(fullKey, string.Empty);
        if (string.IsNullOrWhiteSpace(json))
            return defaultValue;
        
        try
        {
            var cacheItem = JsonSerializer.Deserialize<CacheItem<T>>(json);
            if (cacheItem == null)
                return defaultValue;
            
            // 检查是否过期
            if (cacheItem.ExpirationTime.HasValue && cacheItem.ExpirationTime.Value < DateTime.UtcNow)
            {
                Preferences.Remove(fullKey);
                return defaultValue;
            }
            
            return cacheItem.Value ?? defaultValue;
        }
        catch
        {
            return defaultValue;
        }
    }
    
    public bool HasCache(string key)
    {
        var fullKey = CachePrefix + key;
        if (!Preferences.ContainsKey(fullKey))
            return false;
        
        var json = Preferences.Get(fullKey, string.Empty);
        if (string.IsNullOrWhiteSpace(json))
            return false;
        
        try
        {
            var cacheItem = JsonSerializer.Deserialize<CacheItem<object>>(json);
            if (cacheItem == null)
                return false;
            
            // 检查是否过期
            if (cacheItem.ExpirationTime.HasValue && cacheItem.ExpirationTime.Value < DateTime.UtcNow)
            {
                Preferences.Remove(fullKey);
                return false;
            }
            
            return true;
        }
        catch
        {
            return false;
        }
    }
    
    public void RemoveCache(string key)
    {
        var fullKey = CachePrefix + key;
        Preferences.Remove(fullKey);
    }
    
    public void ClearAllCache()
    {
        // 在 MAUI 中，Preferences 没有直接获取所有键的方法
        // 我们可以维护一个已知缓存键的列表，或者使用其他方法
        // 这里我们暂时不实现清除所有缓存的功能
    }
    
    public void SaveFavorites(List<string> favoriteIds)
    {
        var json = JsonSerializer.Serialize(favoriteIds);
        Preferences.Set(FavoritesKey, json);
    }
    
    public List<string> LoadFavorites()
    {
        var json = Preferences.Get(FavoritesKey, string.Empty);
        if (string.IsNullOrWhiteSpace(json))
            return new List<string>();
        
        try
        {
            return JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
        }
        catch
        {
            return new List<string>();
        }
    }
    
    public void SaveChatHistory(string chatId, List<ChatMessage> messages)
    {
        var fullKey = ChatHistoryPrefix + chatId;
        var json = JsonSerializer.Serialize(messages);
        Preferences.Set(fullKey, json);
    }
    
    public List<ChatMessage> LoadChatHistory(string chatId)
    {
        var fullKey = ChatHistoryPrefix + chatId;
        var json = Preferences.Get(fullKey, string.Empty);
        if (string.IsNullOrWhiteSpace(json))
            return new List<ChatMessage>();
        
        try
        {
            return JsonSerializer.Deserialize<List<ChatMessage>>(json) ?? new List<ChatMessage>();
        }
        catch
        {
            return new List<ChatMessage>();
        }
    }
    
    public void ClearChatHistory(string chatId)
    {
        var fullKey = ChatHistoryPrefix + chatId;
        Preferences.Remove(fullKey);
    }
}

// 数据模型
public class UserProfile
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = "用户";
    public int Age { get; set; } = 25;
    public string Gender { get; set; } = "男";
    public string Bio { get; set; } = "这个人很懒，什么都没有写";
    public string Location { get; set; } = "北京";
    public string Job { get; set; } = "未知";
    public int Height { get; set; } = 175;
    public int Weight { get; set; } = 65;
    public List<string> Hobbies { get; set; } = new List<string>();
    public string Phone { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

public class ChatMessage
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string ChatId { get; set; } = string.Empty;
    public string SenderId { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public bool IsRead { get; set; } = false;
    public MessageType Type { get; set; } = MessageType.Text;
}

public enum MessageType
{
    Text,
    Image,
    Voice,
    Video,
    File
}

public class CacheItem<T>
{
    public T Value { get; set; }
    public DateTime? ExpirationTime { get; set; }
}