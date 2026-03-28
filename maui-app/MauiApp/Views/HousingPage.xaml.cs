using Microsoft.Maui.Controls;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace MauiApp.Views;

public partial class HousingPage : ContentPage
{
    private HousingViewModel _viewModel;
    
    public HousingPage()
    {
        InitializeComponent();
        _viewModel = new HousingViewModel();
        BindingContext = _viewModel;
    }

    private async void OnPublishClicked(object sender, EventArgs e)
    {
        if (_viewModel.CurrentRole == "房东")
        {
            // 显示发布房源表单
            var title = await DisplayPromptAsync("发布房源", "请输入房源标题：", "确定", "取消", "标题", -1, Keyboard.Default);
            if (!string.IsNullOrWhiteSpace(title))
            {
                var location = await DisplayPromptAsync("发布房源", "请输入房源位置：", "确定", "取消", "位置", -1, Keyboard.Default);
                if (!string.IsNullOrWhiteSpace(location))
                {
                    var price = await DisplayPromptAsync("发布房源", "请输入价格（例如：¥3500/月）：", "确定", "取消", "价格", -1, Keyboard.Default);
                    if (!string.IsNullOrWhiteSpace(price))
                    {
                        var type = await DisplayActionSheet("选择房源类型", "取消", null, "整租", "合租", "短租", "其他");
                        if (type != "取消")
                        {
                            var description = await DisplayPromptAsync("发布房源", "请输入房源描述：", "确定", "取消", "描述", -1, Keyboard.Default);
                            
                            var newHousing = new HousingItem
                            {
                                Title = title,
                                Location = location,
                                Price = price,
                                Type = type,
                                Description = description ?? "",
                                IsMyListing = true // 标记为自己的房源
                            };
                            
                            _viewModel.AddHousingItem(newHousing);
                            await DisplayAlert("成功", "房源发布成功！", "确定");
                        }
                    }
                }
            }
        }
        else
        {
            await DisplayAlert("提示", "只有房东身份可以发布房源", "确定");
        }
    }

    private async void OnFavoriteClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.BindingContext is HousingItem item)
        {
            item.IsFavorite = !item.IsFavorite;
            await DisplayAlert("提示", item.IsFavorite ? "已添加到收藏" : "已取消收藏", "确定");
        }
    }

    private async void OnContactClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.BindingContext is HousingItem item)
        {
            await DisplayAlert("联系房东", $"正在联系房源 '{item.Title}' 的房东...", "确定");
            // 在实际应用中，这里可以跳转到聊天页面或拨打电话
        }
    }

    private void OnListViewClicked(object sender, EventArgs e)
    {
        _viewModel.CurrentView = "列表";
        // 更新按钮颜色
        UpdateViewButtons("列表");
    }

    private void OnMapViewClicked(object sender, EventArgs e)
    {
        _viewModel.CurrentView = "地图";
        // 更新按钮颜色
        UpdateViewButtons("地图");
        DisplayAlert("提示", "地图视图功能开发中", "确定");
    }
    
    private void UpdateViewButtons(string selectedView)
    {
        // 在实际应用中，可以更新按钮的视觉状态
    }
    
    // 身份选择改变
    private void OnRoleSelected(object sender, EventArgs e)
    {
        if (sender is Picker picker)
        {
            _viewModel.CurrentRole = picker.SelectedItem?.ToString() ?? "租客";
            _viewModel.RefreshHousingList();
        }
    }
}

public class HousingItem : INotifyPropertyChanged
{
    private string _title;
    private string _location;
    private string _price;
    private string _type;
    private string _description;
    private bool _isFavorite;
    private bool _isMyListing;
    
    public string Title
    {
        get => _title;
        set
        {
            _title = value;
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
    
    public string Price
    {
        get => _price;
        set
        {
            _price = value;
            OnPropertyChanged();
        }
    }
    
    public string Type
    {
        get => _type;
        set
        {
            _type = value;
            OnPropertyChanged();
        }
    }
    
    public string Description
    {
        get => _description;
        set
        {
            _description = value;
            OnPropertyChanged();
        }
    }
    
    public bool IsFavorite
    {
        get => _isFavorite;
        set
        {
            _isFavorite = value;
            OnPropertyChanged();
        }
    }
    
    public bool IsMyListing
    {
        get => _isMyListing;
        set
        {
            _isMyListing = value;
            OnPropertyChanged();
        }
    }
    
    public event PropertyChangedEventHandler PropertyChanged;
    
    protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

// 转换器类
public class FavoriteConverter : IValueConverter
{
    public static FavoriteConverter Instance { get; } = new FavoriteConverter();
    
    public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
    {
        if (value is bool isFavorite)
        {
            return isFavorite ? "❤️" : "🤍";
        }
        return "🤍";
    }
    
    public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class FavoriteTextConverter : IValueConverter
{
    public static FavoriteTextConverter Instance { get; } = new FavoriteTextConverter();
    
    public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
    {
        if (value is bool isFavorite)
        {
            return isFavorite ? "取消收藏" : "收藏";
        }
        return "收藏";
    }
    
    public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class FavoriteColorConverter : IValueConverter
{
    public static FavoriteColorConverter Instance { get; } = new FavoriteColorConverter();
    
    public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
    {
        if (value is bool isFavorite)
        {
            return isFavorite ? Colors.Red : Colors.LightGray;
        }
        return Colors.LightGray;
    }
    
    public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class HousingViewModel : INotifyPropertyChanged
{
    private ObservableCollection<HousingItem> _allHousingList;
    private ObservableCollection<HousingItem> _housingList;
    private string _currentRole = "租客";
    private string _currentView = "列表";
    private string _searchText = "";
    
    public ObservableCollection<HousingItem> HousingList
    {
        get => _housingList;
        set
        {
            _housingList = value;
            OnPropertyChanged();
        }
    }
    
    public string CurrentRole
    {
        get => _currentRole;
        set
        {
            _currentRole = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(IsLandlord));
        }
    }
    
    public string CurrentView
    {
        get => _currentView;
        set
        {
            _currentView = value;
            OnPropertyChanged();
        }
    }
    
    public string SearchText
    {
        get => _searchText;
        set
        {
            _searchText = value;
            OnPropertyChanged();
            FilterHousingList();
        }
    }
    
    public bool IsLandlord => CurrentRole == "房东";
    
    public HousingViewModel()
    {
        _allHousingList = new ObservableCollection<HousingItem>
        {
            new HousingItem { 
                Title = "朝阳区精装一居室", 
                Location = "北京朝阳区", 
                Price = "¥3500/月", 
                Type = "整租",
                Description = "精装修，家电齐全，交通便利，近地铁站",
                IsFavorite = false,
                IsMyListing = false
            },
            new HousingItem { 
                Title = "海淀区合租次卧", 
                Location = "北京海淀区", 
                Price = "¥1800/月", 
                Type = "合租",
                Description = "朝南次卧，室友友好，可短租",
                IsFavorite = true,
                IsMyListing = false
            },
            new HousingItem { 
                Title = "东城区豪华公寓", 
                Location = "北京东城区", 
                Price = "¥6800/月", 
                Type = "整租",
                Description = "豪华装修，视野开阔，配套设施完善",
                IsFavorite = false,
                IsMyListing = true  // 示例：这是我发布的房源
            },
            new HousingItem { 
                Title = "丰台区经济适用房", 
                Location = "北京丰台区", 
                Price = "¥2200/月", 
                Type = "整租",
                Description = "经济实惠，适合单身人士，拎包入住",
                IsFavorite = false,
                IsMyListing = false
            },
            new HousingItem { 
                Title = "西城区学区房", 
                Location = "北京西城区", 
                Price = "¥4500/月", 
                Type = "整租",
                Description = "学区房，周边教育资源丰富，生活便利",
                IsFavorite = true,
                IsMyListing = false
            },
            new HousingItem { 
                Title = "通州区新装修公寓", 
                Location = "北京通州区", 
                Price = "¥2800/月", 
                Type = "整租",
                Description = "全新装修，环境优美，适合家庭居住",
                IsFavorite = false,
                IsMyListing = false
            }
        };
        
        HousingList = new ObservableCollection<HousingItem>(_allHousingList);
    }
    
    public void AddHousingItem(HousingItem item)
    {
        _allHousingList.Insert(0, item);
        RefreshHousingList();
    }
    
    public void RefreshHousingList()
    {
        var filtered = _allHousingList.Where(item =>
        {
            // 根据身份过滤
            if (CurrentRole == "房东" && !item.IsMyListing)
                return false;
                
            // 根据搜索文本过滤
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                var searchLower = SearchText.ToLower();
                if (!item.Title.ToLower().Contains(searchLower) &&
                    !item.Location.ToLower().Contains(searchLower) &&
                    !item.Description.ToLower().Contains(searchLower))
                    return false;
            }
            
            return true;
        }).ToList();
        
        HousingList = new ObservableCollection<HousingItem>(filtered);
    }
    
    public void FilterHousingList()
    {
        RefreshHousingList();
    }
    
    // 获取我的房源（房东身份）
    public ObservableCollection<HousingItem> GetMyListings()
    {
        return new ObservableCollection<HousingItem>(_allHousingList.Where(item => item.IsMyListing));
    }
    
    // 获取收藏的房源（租客身份）
    public ObservableCollection<HousingItem> GetFavorites()
    {
        return new ObservableCollection<HousingItem>(_allHousingList.Where(item => item.IsFavorite));
    }
    
    public event PropertyChangedEventHandler PropertyChanged;
    
    protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}