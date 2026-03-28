using Microsoft.Maui.Controls;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MauiApp.Views;

public partial class HomePage : ContentPage
{
    private HomeViewModel _viewModel;
    
    public HomePage()
    {
        InitializeComponent();
        _viewModel = new HomeViewModel();
        BindingContext = _viewModel;
        UpdateModeColors("Card"); // 默认卡片模式
    }

    private void OnModeButtonClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var mode = button.CommandParameter as string;
        SwitchMode(mode);
    }

    private void SwitchMode(string mode)
    {
        if (mode == "Card")
        {
            CardModePanel.IsVisible = true;
            ListModePanel.IsVisible = false;
            UpdateModeColors("Card");
        }
        else
        {
            CardModePanel.IsVisible = false;
            ListModePanel.IsVisible = true;
            UpdateModeColors("List");
        }
    }

    private void UpdateModeColors(string selectedMode)
    {
        CardModeButton.BackgroundColor = selectedMode == "Card" ? Color.FromArgb("#4CAF50") : Color.FromArgb("#E0E0E0");
        ListModeButton.BackgroundColor = selectedMode == "List" ? Color.FromArgb("#2196F3") : Color.FromArgb("#E0E0E0");
    }

    private async void OnDislikeClicked(object sender, EventArgs e)
    {
        // 移除当前卡片
        var currentCard = _viewModel.GetCurrentCard();
        if (currentCard != null)
        {
            _viewModel.RemoveCurrentCard();
            await DisplayAlert("提示", $"已标记 {currentCard.Name} 为不感兴趣", "确定");
            
            // 如果没有更多卡片，显示提示
            if (_viewModel.Cards.Count == 0)
            {
                await DisplayAlert("提示", "没有更多可匹配的用户了", "确定");
            }
        }
    }

    private async void OnSuperLikeClicked(object sender, EventArgs e)
    {
        var currentCard = _viewModel.GetCurrentCard();
        if (currentCard != null)
        {
            // 模拟超级喜欢
            _viewModel.AddToSuperLikes(currentCard);
            _viewModel.RemoveCurrentCard();
            
            await DisplayAlert("超级喜欢", $"已向 {currentCard.Name} 发送超级喜欢！", "确定");
            
            // 模拟匹配成功
            bool matched = new Random().Next(0, 100) > 50; // 50%匹配概率
            if (matched)
            {
                await DisplayAlert("匹配成功", $"恭喜！{currentCard.Name} 也喜欢了你！可以开始聊天了", "确定");
            }
            
            if (_viewModel.Cards.Count == 0)
            {
                await DisplayAlert("提示", "没有更多可匹配的用户了", "确定");
            }
        }
    }

    private async void OnLikeClicked(object sender, EventArgs e)
    {
        var currentCard = _viewModel.GetCurrentCard();
        if (currentCard != null)
        {
            // 模拟喜欢
            _viewModel.AddToLikes(currentCard);
            _viewModel.RemoveCurrentCard();
            
            await DisplayAlert("喜欢", $"已标记 {currentCard.Name} 为感兴趣", "确定");
            
            // 模拟匹配成功（概率较低）
            bool matched = new Random().Next(0, 100) > 70; // 30%匹配概率
            if (matched)
            {
                await DisplayAlert("匹配成功", $"恭喜！{currentCard.Name} 也喜欢了你！可以开始聊天了", "确定");
            }
            
            if (_viewModel.Cards.Count == 0)
            {
                await DisplayAlert("提示", "没有更多可匹配的用户了", "确定");
            }
        }
    }

    // 为了兼容性保留的旧方法
    private async Task DisplayAlertAsync(string title, string message, string cancel)
    {
        await DisplayAlert(title, message, cancel);
    }
}

public class HomeViewModel : INotifyPropertyChanged
{
    public ObservableCollection<CardItem> Cards { get; set; }
    public ObservableCollection<CardItem> Likes { get; set; }
    public ObservableCollection<CardItem> SuperLikes { get; set; }
    public ObservableCollection<CardItem> Matches { get; set; }
    
    private int _currentCardIndex = 0;
    
    public HomeViewModel()
    {
        Cards = new ObservableCollection<CardItem>
        {
            new CardItem { Name = "张三", Age = 28, Distance = "2km", IntentTitle = "寻找长期伴侣", IntentDescription = "希望找到真诚的另一半", IntentType = "长期关系", Tags = "真诚,稳重", MatchRate = "92%" },
            new CardItem { Name = "李四", Age = 25, Distance = "5km", IntentTitle = "周末约会", IntentDescription = "寻找一起看电影的朋友", IntentType = "朋友约会", Tags = "电影,美食", MatchRate = "85%" },
            new CardItem { Name = "王五", Age = 30, Distance = "3km", IntentTitle = "寻找室友", IntentDescription = "需要合租伙伴", IntentType = "合租", Tags = "整洁,安静", MatchRate = "78%" },
            new CardItem { Name = "赵六", Age = 26, Distance = "8km", IntentTitle = "运动伙伴", IntentDescription = "一起健身跑步", IntentType = "运动伙伴", Tags = "健身,跑步", MatchRate = "90%" },
            new CardItem { Name = "孙七", Age = 29, Distance = "1km", IntentTitle = "咖啡聊天", IntentDescription = "周末一起喝咖啡聊天", IntentType = "社交", Tags = "咖啡,聊天", MatchRate = "88%" },
            new CardItem { Name = "周八", Age = 24, Distance = "4km", IntentTitle = "旅行伙伴", IntentDescription = "寻找一起旅行的朋友", IntentType = "旅行", Tags = "旅行,摄影", MatchRate = "82%" },
            new CardItem { Name = "吴九", Age = 27, Distance = "6km", IntentTitle = "学习伙伴", IntentDescription = "一起学习新技能", IntentType = "学习", Tags = "学习,成长", MatchRate = "87%" }
        };
        
        Likes = new ObservableCollection<CardItem>();
        SuperLikes = new ObservableCollection<CardItem>();
        Matches = new ObservableCollection<CardItem>();
    }
    
    public CardItem GetCurrentCard()
    {
        if (Cards.Count > 0 && _currentCardIndex < Cards.Count)
        {
            return Cards[_currentCardIndex];
        }
        return null;
    }
    
    public void RemoveCurrentCard()
    {
        if (Cards.Count > 0)
        {
            var card = GetCurrentCard();
            if (card != null)
            {
                Cards.Remove(card);
                // 重置索引
                if (_currentCardIndex >= Cards.Count && Cards.Count > 0)
                {
                    _currentCardIndex = Cards.Count - 1;
                }
                OnPropertyChanged(nameof(Cards));
                OnPropertyChanged(nameof(HasCards));
            }
        }
    }
    
    public void AddToLikes(CardItem card)
    {
        Likes.Add(card);
        OnPropertyChanged(nameof(Likes));
        OnPropertyChanged(nameof(LikeCount));
    }
    
    public void AddToSuperLikes(CardItem card)
    {
        SuperLikes.Add(card);
        OnPropertyChanged(nameof(SuperLikes));
        OnPropertyChanged(nameof(SuperLikeCount));
        
        // 模拟匹配（30%概率）
        if (new Random().Next(0, 100) > 70)
        {
            Matches.Add(card);
            OnPropertyChanged(nameof(Matches));
            OnPropertyChanged(nameof(MatchCount));
        }
    }
    
    public void AddToMatches(CardItem card)
    {
        Matches.Add(card);
        OnPropertyChanged(nameof(Matches));
        OnPropertyChanged(nameof(MatchCount));
    }
    
    // 统计属性
    public int LikeCount => Likes.Count;
    public int SuperLikeCount => SuperLikes.Count;
    public int MatchCount => Matches.Count;
    public bool HasCards => Cards.Count > 0;
    
    // 匹配算法（可以根据需求扩展）
    public double CalculateMatchScore(CardItem card1, CardItem card2)
    {
        // 简单的匹配算法示例
        double score = 0;
        
        // 年龄差越小分数越高
        int ageDiff = Math.Abs(card1.Age - card2.Age);
        score += Math.Max(0, 30 - ageDiff);
        
        // 意图类型匹配
        if (card1.IntentType == card2.IntentType)
            score += 20;
        
        // 标签匹配（简单实现）
        var tags1 = card1.Tags.Split(',');
        var tags2 = card2.Tags.Split(',');
        int commonTags = tags1.Intersect(tags2).Count();
        score += commonTags * 5;
        
        return Math.Min(100, score);
    }
    
    public event PropertyChangedEventHandler PropertyChanged;
    
    protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

public class CardItem : INotifyPropertyChanged
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string Distance { get; set; }
    public string IntentTitle { get; set; }
    public string IntentDescription { get; set; }
    public string IntentType { get; set; }
    public string Tags { get; set; }
    public string MatchRate { get; set; }
    
    public event PropertyChangedEventHandler PropertyChanged;
    
    protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}