using Microsoft.Maui.Controls;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MauiApp.Views;

public partial class ChatDetailPage : ContentPage
{
    private ChatDetailViewModel _viewModel;
    
    public ChatDetailPage()
    {
        InitializeComponent();
        _viewModel = new ChatDetailViewModel();
        BindingContext = _viewModel;
        
        // 模拟接收消息（每10秒接收一条）
        StartReceivingMessages();
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private void OnSendClicked(object sender, EventArgs e)
    {
        var messageText = MessageEntry.Text?.Trim();
        if (!string.IsNullOrWhiteSpace(messageText))
        {
            _viewModel.SendMessage(messageText);
            MessageEntry.Text = string.Empty;
            
            // 滚动到底部
            ScrollToBottom();
        }
    }

    private void ScrollToBottom()
    {
        // 这里应该滚动消息列表到底部
        // 在实际应用中，可以使用ScrollView或CollectionView的ScrollTo方法
    }

    private async void StartReceivingMessages()
    {
        // 模拟接收消息
        await Task.Delay(5000); // 5秒后接收第一条消息
        
        Device.StartTimer(TimeSpan.FromSeconds(10), () =>
        {
            if (_viewModel != null)
            {
                _viewModel.ReceiveMessage();
            }
            return true; // 继续定时器
        });
    }
}

public class ChatDetailViewModel : INotifyPropertyChanged
{
    public string ChatWithName { get; set; } = "张三";
    public ObservableCollection<MessageItem> Messages { get; set; }
    
    private List<string> _autoReplies = new List<string>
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
    
    private Random _random = new Random();
    
    public ChatDetailViewModel()
    {
        Messages = new ObservableCollection<MessageItem>
        {
            new MessageItem { Content = "你好！最近怎么样？", Time = "10:30", IsFromMe = false },
            new MessageItem { Content = "我很好，谢谢！你呢？", Time = "10:31", IsFromMe = true },
            new MessageItem { Content = "我也很好。周末有空吗？", Time = "10:32", IsFromMe = false },
            new MessageItem { Content = "有空，一起吃饭？", Time = "10:33", IsFromMe = true },
            new MessageItem { Content = "好啊！我知道一家不错的餐厅。", Time = "10:34", IsFromMe = false },
            new MessageItem { Content = "太好了！几点见面？", Time = "10:35", IsFromMe = true },
            new MessageItem { Content = "晚上7点怎么样？", Time = "10:36", IsFromMe = false },
            new MessageItem { Content = "好的，到时候见！", Time = "10:37", IsFromMe = true }
        };
    }
    
    public void SendMessage(string content)
    {
        var message = new MessageItem 
        { 
            Content = content, 
            Time = DateTime.Now.ToString("HH:mm"), 
            IsFromMe = true 
        };
        Messages.Add(message);
        OnPropertyChanged(nameof(Messages));
        
        // 模拟对方回复（2-5秒后）
        Task.Delay(_random.Next(2000, 5000)).ContinueWith(_ =>
        {
            Device.BeginInvokeOnMainThread(() =>
            {
                ReceiveMessage();
            });
        });
    }
    
    public void ReceiveMessage()
    {
        if (_autoReplies.Count > 0)
        {
            var reply = _autoReplies[_random.Next(0, _autoReplies.Count)];
            var message = new MessageItem 
            { 
                Content = reply, 
                Time = DateTime.Now.ToString("HH:mm"), 
                IsFromMe = false 
            };
            Messages.Add(message);
            OnPropertyChanged(nameof(Messages));
        }
    }
    
    // 消息统计
    public int TotalMessages => Messages.Count;
    public int MyMessages => Messages.Count(m => m.IsFromMe);
    public int OtherMessages => Messages.Count(m => !m.IsFromMe);
    
    // 搜索消息
    public List<MessageItem> SearchMessages(string keyword)
    {
        return Messages
            .Where(m => m.Content.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
    
    // 清除聊天记录
    public void ClearChat()
    {
        Messages.Clear();
        OnPropertyChanged(nameof(Messages));
        OnPropertyChanged(nameof(TotalMessages));
    }
    
    public event PropertyChangedEventHandler PropertyChanged;
    
    protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

public class MessageItem : INotifyPropertyChanged
{
    private string _content;
    private string _time;
    private bool _isFromMe;
    
    public string Content
    {
        get => _content;
        set
        {
            _content = value;
            OnPropertyChanged();
        }
    }
    
    public string Time
    {
        get => _time;
        set
        {
            _time = value;
            OnPropertyChanged();
        }
    }
    
    public bool IsFromMe
    {
        get => _isFromMe;
        set
        {
            _isFromMe = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(IsFromOther));
        }
    }
    
    public bool IsFromOther => !IsFromMe;
    
    // 消息状态（发送中、已发送、已读）
    public MessageStatus Status { get; set; } = MessageStatus.Sent;
    
    // 消息类型（文本、图片、语音、视频）
    public MessageType Type { get; set; } = MessageType.Text;
    
    public event PropertyChangedEventHandler PropertyChanged;
    
    protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

public enum MessageStatus
{
    Sending,    // 发送中
    Sent,       // 已发送
    Delivered,  // 已送达
    Read        // 已读
}

public enum MessageType
{
    Text,       // 文本
    Image,      // 图片
    Voice,      // 语音
    Video,      // 视频
    Location,   // 位置
    File        // 文件
}