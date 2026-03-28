using Microsoft.Maui.Controls;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace MauiApp.Views;

public partial class ChatPage : ContentPage
{
    public ChatPage()
    {
        InitializeComponent();
        BindingContext = new ChatViewModel();
    }
}

public class ChatItem : INotifyPropertyChanged
{
    public string Name { get; set; }
    public string LastMessage { get; set; }
    public string Time { get; set; }
    public bool HasUnread { get; set; }
    public int UnreadCount { get; set; }
    
    public event PropertyChangedEventHandler PropertyChanged;
}

public class ChatViewModel : INotifyPropertyChanged
{
    public ObservableCollection<ChatItem> ChatList { get; set; }
    
    public ChatViewModel()
    {
        ChatList = new ObservableCollection<ChatItem>
        {
            new ChatItem { Name = "张三", LastMessage = "你好！最近怎么样？", Time = "10:30", HasUnread = true, UnreadCount = 3 },
            new ChatItem { Name = "李四", LastMessage = "周末一起吃饭吗？", Time = "昨天", HasUnread = false, UnreadCount = 0 },
            new ChatItem { Name = "王五", LastMessage = "照片已发送", Time = "昨天", HasUnread = true, UnreadCount = 1 },
            new ChatItem { Name = "赵六", LastMessage = "好的，没问题！", Time = "前天", HasUnread = false, UnreadCount = 0 },
            new ChatItem { Name = "孙七", LastMessage = "语音消息", Time = "3天前", HasUnread = false, UnreadCount = 0 },
            new ChatItem { Name = "周八", LastMessage = "租房信息已更新", Time = "3天前", HasUnread = true, UnreadCount = 5 },
            new ChatItem { Name = "吴九", LastMessage = "谢谢你的帮助！", Time = "一周前", HasUnread = false, UnreadCount = 0 },
            new ChatItem { Name = "郑十", LastMessage = "明天见面聊", Time = "一周前", HasUnread = false, UnreadCount = 0 }
        };
    }
    
    public event PropertyChangedEventHandler PropertyChanged;
}