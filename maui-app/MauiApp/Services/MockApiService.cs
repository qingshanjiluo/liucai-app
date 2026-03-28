using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MauiApp.Views;

namespace MauiApp.Services;

public interface IApiService
{
    // 用户认证
    Task<AuthResponse> LoginAsync(LoginRequest request);
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
    Task<bool> LogoutAsync();
    Task<UserProfile> GetUserProfileAsync();
    Task<bool> UpdateUserProfileAsync(UserProfile profile);
    
    // 卡片匹配
    Task<List<CardItem>> GetCardsAsync(int page = 1, int pageSize = 10);
    Task<MatchResponse> LikeCardAsync(string cardId);
    Task<MatchResponse> SuperLikeCardAsync(string cardId);
    Task<bool> DislikeCardAsync(string cardId);
    Task<List<MatchItem>> GetMatchesAsync();
    
    // 聊天
    Task<List<ChatItem>> GetChatListAsync();
    Task<List<MessageItem>> GetChatMessagesAsync(string chatId, int page = 1, int pageSize = 20);
    Task<MessageItem> SendMessageAsync(string chatId, string content);
    Task<bool> MarkMessagesAsReadAsync(string chatId);
    
    // 房源
    Task<List<HousingItem>> GetHousingListAsync(string role = "租客", int page = 1, int pageSize = 10);
    Task<HousingItem> GetHousingDetailAsync(string housingId);
    Task<HousingItem> CreateHousingAsync(CreateHousingRequest request);
    Task<bool> UpdateHousingAsync(string housingId, UpdateHousingRequest request);
    Task<bool> DeleteHousingAsync(string housingId);
    Task<bool> ToggleFavoriteHousingAsync(string housingId);
    Task<List<HousingItem>> GetFavoriteHousingAsync();
    
    // 设置
    Task<AppSettings> GetSettingsAsync();
    Task<bool> UpdateSettingsAsync(AppSettings settings);
    
    // 实用方法
    Task<bool> UploadImageAsync(byte[] imageData, string fileName);
    Task<List<string>> SearchAsync(string keyword, string category);
}

public class MockApiService : IApiService
{
    private readonly Random _random = new Random();
    private readonly List<CardItem> _mockCards;
    private readonly List<ChatItem> _mockChats;
    private readonly List<HousingItem> _mockHousing;
    private readonly List<MessageItem> _mockMessages;
    
    private UserProfile _currentUser;
    private AppSettings _appSettings;
    
    public MockApiService()
    {
        // 初始化模拟数据
        _mockCards = GenerateMockCards(50);
        _mockChats = GenerateMockChats(15);
        _mockHousing = GenerateMockHousing(30);
        _mockMessages = GenerateMockMessages(100);
        
        // 初始化当前用户
        _currentUser = new UserProfile
        {
            Id = "user_001",
            Name = "张三",
            Age = 28,
            Gender = "男",
            Bio = "热爱生活，喜欢旅行和美食",
            Location = "北京",
            Job = "软件工程师",
            Height = 178,
            Weight = 70,
            Hobbies = new List<string> { "旅行", "美食", "电影", "运动" },
            CreatedAt = DateTime.UtcNow.AddMonths(-6),
            UpdatedAt = DateTime.UtcNow
        };
        
        // 初始化应用设置
        _appSettings = new AppSettings
        {
            NotificationsEnabled = true,
            PrivacyMode = false,
            Theme = "浅色",
            Language = "中文",
            SearchRadius = 50,
            ShowOnlineStatus = true,
            AutoPlayVideos = false
        };
    }
    
    #region 用户认证
    
    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        await SimulateNetworkDelay(800);
        
        // 模拟登录逻辑
        if (string.IsNullOrEmpty(request.Username) || string.IsNullOrEmpty(request.Password))
            return new AuthResponse { Success = false, Message = "用户名或密码不能为空" };
        
        if (request.Username == "admin" && request.Password == "123456")
        {
            return new AuthResponse
            {
                Success = true,
                Message = "登录成功",
                Token = "mock_jwt_token_" + Guid.NewGuid().ToString(),
                User = _currentUser
            };
        }
        
        return new AuthResponse { Success = false, Message = "用户名或密码错误" };
    }
    
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        await SimulateNetworkDelay(1000);
        
        // 模拟注册逻辑
        if (string.IsNullOrEmpty(request.Username) || 
            string.IsNullOrEmpty(request.Password) || 
            string.IsNullOrEmpty(request.Phone))
            return new AuthResponse { Success = false, Message = "请填写完整信息" };
        
        if (request.Password != request.ConfirmPassword)
            return new AuthResponse { Success = false, Message = "两次密码不一致" };
        
        // 创建新用户
        var newUser = new UserProfile
        {
            Id = "user_" + Guid.NewGuid().ToString().Substring(0, 8),
            Name = request.Username,
            Age = request.Age ?? 25,
            Gender = request.Gender ?? "男",
            Phone = request.Phone,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        
        _currentUser = newUser;
        
        return new AuthResponse
        {
            Success = true,
            Message = "注册成功",
            Token = "mock_jwt_token_" + Guid.NewGuid().ToString(),
            User = newUser
        };
    }
    
    public async Task<bool> LogoutAsync()
    {
        await SimulateNetworkDelay(300);
        // 模拟登出逻辑
        return true;
    }
    
    public async Task<UserProfile> GetUserProfileAsync()
    {
        await SimulateNetworkDelay(500);
        return _currentUser;
    }
    
    public async Task<bool> UpdateUserProfileAsync(UserProfile profile)
    {
        await SimulateNetworkDelay(600);
        
        // 更新用户资料
        _currentUser.Name = profile.Name;
        _currentUser.Age = profile.Age;
        _currentUser.Gender = profile.Gender;
        _currentUser.Bio = profile.Bio;
        _currentUser.Location = profile.Location;
        _currentUser.Job = profile.Job;
        _currentUser.Height = profile.Height;
        _currentUser.Weight = profile.Weight;
        _currentUser.Hobbies = profile.Hobbies;
        _currentUser.UpdatedAt = DateTime.UtcNow;
        
        return true;
    }
    
    #endregion
    
    #region 卡片匹配
    
    public async Task<List<CardItem>> GetCardsAsync(int page = 1, int pageSize = 10)
    {
        await SimulateNetworkDelay(500);
        
        var startIndex = (page - 1) * pageSize;
        var endIndex = Math.Min(startIndex + pageSize, _mockCards.Count);
        
        if (startIndex >= _mockCards.Count)
            return new List<CardItem>();
        
        return _mockCards.Skip(startIndex).Take(pageSize).ToList();
    }
    
    public async Task<MatchResponse> LikeCardAsync(string cardId)
    {
        await SimulateNetworkDelay(300);
        
        var card = _mockCards.FirstOrDefault(c => c.Id == cardId);
        if (card == null)
            return new MatchResponse { Success = false, Message = "卡片不存在" };
        
        // 模拟匹配逻辑（30%概率匹配成功）
        var isMatch = _random.Next(0, 100) < 30;
        
        return new MatchResponse
        {
            Success = true,
            Message = isMatch ? "匹配成功！" : "已喜欢",
            IsMatch = isMatch,
            MatchedUser = isMatch ? card : null
        };
    }
    
    public async Task<MatchResponse> SuperLikeCardAsync(string cardId)
    {
        await SimulateNetworkDelay(400);
        
        var card = _mockCards.FirstOrDefault(c => c.Id == cardId);
        if (card == null)
            return new MatchResponse { Success = false, Message = "卡片不存在" };
        
        // 超级喜欢有更高匹配概率（60%）
        var isMatch = _random.Next(0, 100) < 60;
        
        return new MatchResponse
        {
            Success = true,
            Message = isMatch ? "超级喜欢匹配成功！" : "已超级喜欢",
            IsMatch = isMatch,
            MatchedUser = isMatch ? card : null
        };
    }
    
    public async Task<bool> DislikeCardAsync(string cardId)
    {
        await SimulateNetworkDelay(200);
        return true;
    }
    
    public async Task<List<MatchItem>> GetMatchesAsync()
    {
        await SimulateNetworkDelay(400);
        
        // 从卡片中随机选择一些作为匹配
        var matchedCards = _mockCards
            .Where(c => _random.Next(0, 100) < 40) // 40%概率成为匹配
            .Take(8)
            .Select(c => new MatchItem
            {
                Id = "match_" + Guid.NewGuid().ToString().Substring(0, 8),
                User = c,
                MatchedAt = DateTime.UtcNow.AddDays(-_random.Next(0, 30)),
                LastMessage = _random.Next(0, 100) < 70 ? "你好！" : null,
                UnreadCount = _random.Next(0, 5)
            })
            .ToList();
        
        return matchedCards;
    }
    
    #endregion
    
    #region 聊天
    
    public async Task<List<ChatItem>> GetChatListAsync()
    {
        await SimulateNetworkDelay(300);
        return _mockChats;
    }
    
    public async Task<List<MessageItem>> GetChatMessagesAsync(string chatId, int page = 1, int pageSize = 20)
    {
        await SimulateNetworkDelay(400);
        
        // 过滤出属于该聊天的消息
        var chatMessages = _mockMessages
            .Where(m => m.ChatId == chatId)
            .OrderByDescending(m => m.Timestamp)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .OrderBy(m => m.Timestamp)
            .ToList();
        
        return chatMessages;
    }
    
    public async Task<MessageItem> SendMessageAsync(string chatId, string content)
    {
        await SimulateNetworkDelay(200);
        
        var newMessage = new MessageItem
        {
            Id = "msg_" + Guid.NewGuid().ToString().Substring(0, 8),
            ChatId = chatId,
            SenderId = _currentUser.Id,
            Content = content,
            Timestamp = DateTime.UtcNow,
            IsRead = false,
            Type = MessageType.Text
        };
        
        _mockMessages.Add(newMessage);
        
        // 模拟对方回复（50%概率）
        if (_random.Next(0, 100) < 50)
        {
            await Task.Delay(2000); // 2秒后回复
            
            var replyMessages = new List<string>
            {
                "你好！",
                "最近怎么样？",
                "周末有空吗？",
                "一起吃饭怎么样？",
                "好的，没问题！",
                "谢谢你的消息",
                "我也这么觉得",
                "哈哈，真有趣",
                "明天见面聊？",
                "好的，到时候见"
            };
            
            var reply = new MessageItem
            {
                Id = "msg_" + Guid.NewGuid().ToString().Substring(0, 8),
                ChatId = chatId,
                SenderId = "other_user",
                Content = replyMessages[_random.Next(0, replyMessages.Count)],
                Timestamp = DateTime.UtcNow.AddSeconds(2),
                IsRead = false,
                Type = MessageType.Text
            };
            
            _mockMessages.Add(reply);
        }
        
        return newMessage;
    }
    
    public async Task<bool> MarkMessagesAsReadAsync(string chatId)
    {
        await SimulateNetworkDelay(200);
        
        var unreadMessages = _mockMessages
            .Where(m => m.ChatId == chatId && !m.IsRead && m.SenderId != _currentUser.Id)
            .ToList();
        
        foreach (var message in unreadMessages)
        {
            message.IsRead = true;
        }
        
        return true;
    }
    
    #endregion
    
    #region 房源
    
    public async Task<List<HousingItem>> GetHousingListAsync(string role = "租客", int page = 1, int pageSize = 10)
    {
        await SimulateNetworkDelay(400);
        
        var filteredHousing = role == "房东" 
            ? _mockHousing.Where(h => h.IsMyListing).ToList()
            : _mockHousing;
        
        var startIndex = (page - 1) * pageSize;
        var endIndex = Math.Min(startIndex + pageSize, filteredHousing.Count);
        
        if (startIndex >= filteredHousing.Count)
            return new List<HousingItem>();
        
        return filteredHousing.Skip(startIndex).Take(pageSize).ToList();
    }
    
    public async Task<HousingItem> GetHousingDetailAsync(string housingId)
    {
        await SimulateNetworkDelay(300);
        return _mockHousing.FirstOrDefault(h => h.Id == housingId);
    }
    
    public async Task<HousingItem> CreateHousingAsync(CreateHousingRequest request)
    {
        await SimulateNetworkDelay(600);
        
        var newHousing = new HousingItem
        {
            Id = "housing_" + Guid.NewGuid().ToString().Substring(0, 8),
            Title = request.Title,
            Location = request.Location,
            Price = request.Price,
            Type = request.Type,
            Description = request.Description,
            Area = request.Area,
            RoomCount = request.RoomCount,
            BathroomCount = request.BathroomCount,
            IsMyListing = true,
            IsFavorite = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        
        _mockHousing.Insert(0, newHousing);
        return newHousing;
    }
    
    public async Task<bool> UpdateHousingAsync(string housingId, UpdateHousingRequest request)
    {
        await SimulateNetworkDelay(500);
        
        var housing = _mockHousing.FirstOrDefault(h => h.Id == housingId);
        if (housing == null)
            return false;
        
        housing.Title = request.Title ?? housing.Title;
        housing.Location = request.Location ?? housing.Location;
        housing.Price = request.Price ?? housing.Price;
        housing.Type = request.Type ?? housing.Type;
        housing.Description = request.Description ?? housing.Description;
        housing.Area = request.Area ?? housing.Area;
        housing.RoomCount = request.RoomCount ?? housing.RoomCount;
        housing.BathroomCount = request.BathroomCount ?? housing.BathroomCount;
        housing.UpdatedAt = DateTime.UtcNow;
        
        return true;
    }
    
    public async Task<bool> DeleteHousingAsync(string housingId)
    {
        await SimulateNetworkDelay(300);
        
        var housing = _mockHousing.FirstOrDefault(h => h.Id == housingId);
        if (housing == null)
            return false;
        
        return _mockHousing.Remove(housing);
    }
    
    public async Task<bool> ToggleFavoriteHousingAsync(string housingId)
    {
        await SimulateNetworkDelay(200);
        
        var housing = _mockHousing.FirstOrDefault(h => h.Id == housingId);
        if (housing == null)
            return false;
        
        housing.IsFavorite = !housing.IsFavorite;
        return true;
    }
    
    public async Task<List<HousingItem>> GetFavoriteHousingAsync()
    {
        await SimulateNetworkDelay(300);
        return _mockHousing.Where(h => h.IsFavorite).ToList();
    }
    
    #endregion
    
    #region 设置
    
    public async Task<AppSettings> GetSettingsAsync()
    {
        await SimulateNetworkDelay(200);
        return _appSettings;
    }
    
    public async Task<bool> UpdateSettingsAsync(AppSettings settings)
    {
        await SimulateNetworkDelay(300);
        
        _appSettings.NotificationsEnabled = settings.NotificationsEnabled;
        _appSettings.PrivacyMode = settings.PrivacyMode;
        _appSettings.Theme = settings.Theme;
        _appSettings.Language = settings.Language;
        _appSettings.SearchRadius = settings.SearchRadius;
        _appSettings.ShowOnlineStatus = settings.ShowOnlineStatus;
        _appSettings.AutoPlayVideos = settings.AutoPlayVideos;
        
        return true;
    }
    
    #endregion
    
    #region 实用方法
    
    public async Task<bool> UploadImageAsync(byte[] imageData, string fileName)
    {
        await SimulateNetworkDelay(1000);
        // 模拟上传成功
        return imageData != null && imageData.Length > 0;
    }
    
    public async Task<List<string>> SearchAsync(string keyword, string category)
    {
        await SimulateNetworkDelay(400);
        
        if (string.IsNullOrWhiteSpace(keyword))
            return new List<string>();
        
        var results = new List<string>();
        
        if (category == "用户" || string.IsNullOrEmpty(category))
        {
            results.AddRange(_mockCards
                .Where(c => c.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                           c.Bio.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                .Select(c => $"用户: {c.Name}"));
        }
        
        if (category == "房源" || string.IsNullOrEmpty(category))
        {
            results.AddRange(_mockHousing
                .Where(h => h.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                           h.Location.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                           h.Description.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                .Select(h => $"房源: {h.Title}"));
        }
        
        return results.Take(10).ToList();
    }
    
    #endregion
    
    #region 辅助方法
    
    private async Task SimulateNetworkDelay(int milliseconds)
    {
        await Task.Delay(milliseconds);
    }
    
    private List<CardItem> GenerateMockCards(int count)
    {
        var cards = new List<CardItem>();
        var names = new[] { "张三", "李四", "王五", "赵六", "钱七", "孙八", "周九", "吴十", "郑十一", "王十二" };
        var cities = new[] { "北京", "上海", "广州", "深圳", "杭州", "成都", "武汉", "南京", "西安", "重庆" };
        var hobbies = new[] { "旅行", "美食", "电影", "运动", "音乐", "阅读", "游戏", "摄影", "绘画", "舞蹈" };
        
        for (int i = 0; i < count; i++)
        {
            var card = new CardItem
            {
                Id = "card_" + Guid.NewGuid().ToString().Substring(0, 8),
                Name = names[_random.Next(0, names.Length)],
                Age = _random.Next(18, 40),
                Distance = $"{_random.Next(1, 50)}km",
                IntentTitle = _random.Next(0, 100) < 50 ? "寻找长期关系" : "寻找朋友",
                IntentDescription = "希望找到志同道合的人",
                IntentType = _random.Next(0, 100) < 70 ? "认真恋爱" : "交友",
                Tags = string.Join(", ", hobbies.OrderBy(x => _random.Next()).Take(3)),
                MatchRate = $"{_random.Next(60, 95)}%",
                Bio = $"我是{names[_random.Next(0, names.Length)]}，来自{cities[_random.Next(0, cities.Length)]}，喜欢{hobbies[_random.Next(0, hobbies.Length)]}。",
                Gender = _random.Next(0, 100) < 50 ? "男" : "女",
                Location = cities[_random.Next(0, cities.Length)],
                Job = new[] { "软件工程师", "设计师", "教师", "医生", "销售", "学生", "自由职业者" }[_random.Next(0, 7)],
                Height = _random.Next(155, 185),
                Weight = _random.Next(45, 85)
            };
            cards.Add(card);
        }
        return cards;
    }
    
    private List<ChatItem> GenerateMockChats(int count)
    {
        var chats = new List<ChatItem>();
        var names = new[] { "张三", "李四", "王五", "赵六", "钱七", "孙八", "周九", "吴十" };
        var messages = new[] { "你好！", "最近怎么样？", "周末有空吗？", "一起吃饭怎么样？", "好的，没问题！" };
        
        for (int i = 0; i < count; i++)
        {
            var chat = new ChatItem
            {
                Id = "chat_" + Guid.NewGuid().ToString().Substring(0, 8),
                Name = names[_random.Next(0, names.Length)],
                LastMessage = messages[_random.Next(0, messages.Length)],
                Time = DateTime.Now.AddHours(-_random.Next(1, 72)).ToString("HH:mm"),
                HasUnread = _random.Next(0, 100) < 50,
                UnreadCount = _random.Next(0, 5)
            };
            chats.Add(chat);
        }
        return chats;
    }
    
    private List<HousingItem> GenerateMockHousing(int count)
    {
        var housingList = new List<HousingItem>();
        var titles = new[] { "温馨单间", "豪华公寓", "舒适一居", "经济合租", "精装两居", "别墅出租", "学区房", "地铁附近" };
        var locations = new[] { "北京朝阳", "上海浦东", "广州天河", "深圳南山", "杭州西湖", "成都锦江", "武汉江汉", "南京鼓楼" };
        var types = new[] { "整租", "合租", "公寓", "别墅", "民宿" };
        
        for (int i = 0; i < count; i++)
        {
            var housing = new HousingItem
            {
                Id = "housing_" + Guid.NewGuid().ToString().Substring(0, 8),
                Title = titles[_random.Next(0, titles.Length)],
                Location = locations[_random.Next(0, locations.Length)],
                Price = $"{_random.Next(1000, 8000)}元/月",
                Type = types[_random.Next(0, types.Length)],
                Description = "交通便利，设施齐全，环境优美，拎包入住。",
                Area = _random.Next(30, 150),
                RoomCount = _random.Next(1, 4),
                BathroomCount = _random.Next(1, 3),
                IsMyListing = _random.Next(0, 100) < 20,
                IsFavorite = _random.Next(0, 100) < 30,
                CreatedAt = DateTime.UtcNow.AddDays(-_random.Next(0, 365)),
                UpdatedAt = DateTime.UtcNow.AddDays(-_random.Next(0, 30))
            };
            housingList.Add(housing);
        }
        return housingList;
    }
    
    private List<MessageItem> GenerateMockMessages(int count)
    {
        var messages = new List<MessageItem>();
        var contents = new[] { "你好！", "最近怎么样？", "周末有空吗？", "一起吃饭怎么样？", "好的，没问题！", "谢谢你的消息", "我也这么觉得", "哈哈，真有趣", "明天见面聊？", "好的，到时候见" };
        
        for (int i = 0; i < count; i++)
        {
            var message = new MessageItem
            {
                Id = "msg_" + Guid.NewGuid().ToString().Substring(0, 8),
                ChatId = "chat_" + _random.Next(1, 10),
                SenderId = _random.Next(0, 100) < 50 ? "user_001" : "other_user",
                Content = contents[_random.Next(0, contents.Length)],
                Timestamp = DateTime.UtcNow.AddHours(-_random.Next(0, 168)),
                IsRead = _random.Next(0, 100) < 80,
                Type = MessageType.Text
            };
            messages.Add(message);
        }
        return messages;
    }
    
    #endregion
    
    #region 数据模型类
    
    public class LoginRequest
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }
    
    public class RegisterRequest
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
        public string Phone { get; set; }
        public int? Age { get; set; }
        public string Gender { get; set; }
    }
    
    public class AuthResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string Token { get; set; }
        public UserProfile User { get; set; }
    }
    
    
    public class MatchResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public bool IsMatch { get; set; }
        public CardItem MatchedUser { get; set; }
    }
    
    public class MatchItem
    {
        public string Id { get; set; }
        public CardItem User { get; set; }
        public DateTime MatchedAt { get; set; }
        public string LastMessage { get; set; }
        public int UnreadCount { get; set; }
    }
    
    public class CreateHousingRequest
    {
        public string Title { get; set; }
        public string Location { get; set; }
        public string Price { get; set; }
        public string Type { get; set; }
        public string Description { get; set; }
        public int Area { get; set; }
        public int RoomCount { get; set; }
        public int BathroomCount { get; set; }
    }
    
    public class UpdateHousingRequest
    {
        public string Title { get; set; }
        public string Location { get; set; }
        public string Price { get; set; }
        public string Type { get; set; }
        public string Description { get; set; }
        public int? Area { get; set; }
        public int? RoomCount { get; set; }
        public int? BathroomCount { get; set; }
    }
    
    public class AppSettings
    {
        public bool NotificationsEnabled { get; set; }
        public bool PrivacyMode { get; set; }
        public string Theme { get; set; }
        public string Language { get; set; }
        public int SearchRadius { get; set; }
        public bool ShowOnlineStatus { get; set; }
        public bool AutoPlayVideos { get; set; }
    }
    
    // 扩展现有的CardItem类以包含额外属性
    public class CardItem
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Distance { get; set; }
        public string IntentTitle { get; set; }
        public string IntentDescription { get; set; }
        public string IntentType { get; set; }
        public string Tags { get; set; }
        public string MatchRate { get; set; }
        public string Bio { get; set; }
        public string Gender { get; set; }
        public string Location { get; set; }
        public string Job { get; set; }
        public int Height { get; set; }
        public int Weight { get; set; }
    }
    
    // 扩展现有的HousingItem类以包含额外属性
    public class HousingItem
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Location { get; set; }
        public string Price { get; set; }
        public string Type { get; set; }
        public string Description { get; set; }
        public int Area { get; set; }
        public int RoomCount { get; set; }
        public int BathroomCount { get; set; }
        public bool IsMyListing { get; set; }
        public bool IsFavorite { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
    
    // 扩展现有的ChatItem类以包含额外属性
    public class ChatItem
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string LastMessage { get; set; }
        public string Time { get; set; }
        public bool HasUnread { get; set; }
        public int UnreadCount { get; set; }
    }
    
    // 扩展现有的MessageItem类以包含额外属性
    public class MessageItem
    {
        public string Id { get; set; }
        public string ChatId { get; set; }
        public string SenderId { get; set; }
        public string Content { get; set; }
        public DateTime Timestamp { get; set; }
        public bool IsRead { get; set; }
        public MessageType Type { get; set; }
    }
    
    public enum MessageType
    {
        Text,
        Image,
        Voice,
        Video
    }
    
    #endregion