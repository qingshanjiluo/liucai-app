using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MauiApp.Views;

public partial class ProfilePage : ContentPage
{
    private ProfileViewModel _viewModel;
    
    public ProfilePage()
    {
        InitializeComponent();
        _viewModel = new ProfileViewModel();
        BindingContext = _viewModel;
    }

    private async void OnEditProfileClicked(object sender, EventArgs e)
    {
        // 显示简单的编辑弹窗
        var result = await DisplayPromptAsync("编辑姓名", "请输入新的姓名：", "确定", "取消", "姓名", -1, Keyboard.Default, _viewModel.UserProfile.Name);
        
        if (!string.IsNullOrWhiteSpace(result))
        {
            _viewModel.UserProfile.Name = result;
            _viewModel.SaveUserData();
            await DisplayAlert("提示", "姓名已更新", "确定");
        }
    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        bool answer = await DisplayAlert("确认", "确定要退出登录吗？", "确定", "取消");
        if (answer)
        {
            // 清除用户数据
            _viewModel.ClearUserData();
            await DisplayAlert("提示", "已退出登录", "确定");
            
            // 导航到登录页面
            await Navigation.PopToRootAsync();
        }
    }
    
    // 页面显示时刷新数据
    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.LoadUserData();
    }
}

public class ProfileViewModel : INotifyPropertyChanged
{
    private UserProfile _userProfile;
    
    public UserProfile UserProfile
    {
        get => _userProfile;
        set
        {
            _userProfile = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(Name));
            OnPropertyChanged(nameof(Age));
            OnPropertyChanged(nameof(Gender));
            OnPropertyChanged(nameof(VIPLevel));
        }
    }
    
    public string Name => UserProfile?.Name ?? "张三";
    public int Age => UserProfile?.Age ?? 28;
    public string Gender => UserProfile?.Gender ?? "男";
    public string VIPLevel => UserProfile?.VIPLevel ?? "VIP会员";
    
    // 统计信息
    public int MatchCount { get; set; } = 128;
    public int ChatCount { get; set; } = 56;
    public string MatchRate { get; set; } = "89%";
    
    // 设置
    public bool NotificationsEnabled { get; set; } = true;
    public bool PrivacyMode { get; set; } = false;
    public string Theme { get; set; } = "浅色";
    
    public ProfileViewModel()
    {
        UserProfile = new UserProfile
        {
            Name = "张三",
            Age = 28,
            Gender = "男",
            VIPLevel = "VIP会员",
            Bio = "热爱生活，喜欢旅行和美食",
            Location = "北京",
            Job = "软件工程师",
            Height = 178,
            Weight = 70,
            Hobbies = new ObservableCollection<string> { "旅行", "美食", "电影", "运动" }
        };
        
        LoadSettings();
    }
    
    public void LoadUserData()
    {
        // 这里可以从本地存储或API加载用户数据
        // 暂时使用模拟数据
    }
    
    public void SaveUserData()
    {
        // 保存用户资料到本地存储
        // 在实际应用中，这里会调用Preferences或SecureStorage
        Preferences.Set("UserName", UserProfile.Name);
        Preferences.Set("UserAge", UserProfile.Age);
        Preferences.Set("UserGender", UserProfile.Gender);
        Preferences.Set("UserVIPLevel", UserProfile.VIPLevel);
        Preferences.Set("UserBio", UserProfile.Bio);
        Preferences.Set("UserLocation", UserProfile.Location);
        Preferences.Set("UserJob", UserProfile.Job);
        Preferences.Set("UserHeight", UserProfile.Height);
        Preferences.Set("UserWeight", UserProfile.Weight);
        
        // 保存爱好（JSON序列化）
        var hobbiesJson = System.Text.Json.JsonSerializer.Serialize(UserProfile.Hobbies);
        Preferences.Set("UserHobbies", hobbiesJson);
    }
    
    public void LoadSettings()
    {
        // 从本地存储加载设置
        NotificationsEnabled = Preferences.Get("NotificationsEnabled", true);
        PrivacyMode = Preferences.Get("PrivacyMode", false);
        Theme = Preferences.Get("Theme", "浅色");
    }
    
    public void SaveSettings()
    {
        // 保存设置到本地存储
        Preferences.Set("NotificationsEnabled", NotificationsEnabled);
        Preferences.Set("PrivacyMode", PrivacyMode);
        Preferences.Set("Theme", Theme);
    }
    
    public void ClearUserData()
    {
        // 清除用户数据
        Preferences.Clear();
        UserProfile = new UserProfile();
    }
    
    public event PropertyChangedEventHandler PropertyChanged;
    
    protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

public class UserProfile : INotifyPropertyChanged
{
    private string _name;
    private int _age;
    private string _gender;
    private string _vipLevel;
    private string _bio;
    private string _location;
    private string _job;
    private int _height;
    private int _weight;
    private ObservableCollection<string> _hobbies;
    
    public string Name
    {
        get => _name;
        set
        {
            _name = value;
            OnPropertyChanged();
        }
    }
    
    public int Age
    {
        get => _age;
        set
        {
            _age = value;
            OnPropertyChanged();
        }
    }
    
    public string Gender
    {
        get => _gender;
        set
        {
            _gender = value;
            OnPropertyChanged();
        }
    }
    
    public string VIPLevel
    {
        get => _vipLevel;
        set
        {
            _vipLevel = value;
            OnPropertyChanged();
        }
    }
    
    public string Bio
    {
        get => _bio;
        set
        {
            _bio = value;
            OnPropertyChanged();
        }
    }
    
    public string Location
    {
        get => _location;
        set
        {
            _location = value;
            OnPropertyChanged();
        }
    }
    
    public string Job
    {
        get => _job;
        set
        {
            _job = value;
            OnPropertyChanged();
        }
    }
    
    public int Height
    {
        get => _height;
        set
        {
            _height = value;
            OnPropertyChanged();
        }
    }
    
    public int Weight
    {
        get => _weight;
        set
        {
            _weight = value;
            OnPropertyChanged();
        }
    }
    
    public ObservableCollection<string> Hobbies
    {
        get => _hobbies;
        set
        {
            _hobbies = value;
            OnPropertyChanged();
        }
    }
    
    public event PropertyChangedEventHandler PropertyChanged;
    
    protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}