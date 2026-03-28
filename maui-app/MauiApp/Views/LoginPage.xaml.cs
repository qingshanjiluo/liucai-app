using Microsoft.Maui.Controls;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MauiApp.Views;

public partial class LoginPage : ContentPage, INotifyPropertyChanged
{
    private int _verificationCountdown = 0;
    private bool _isSendingVerification = false;
    
    public LoginPage()
    {
        InitializeComponent();
        BindingContext = this;
        UpdateTabColors("Login"); // 默认选中登录
    }

    // 验证码倒计时相关属性
    public int VerificationCountdown
    {
        get => _verificationCountdown;
        set
        {
            _verificationCountdown = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(VerificationButtonText));
            OnPropertyChanged(nameof(IsVerificationEnabled));
        }
    }

    public bool IsSendingVerification
    {
        get => _isSendingVerification;
        set
        {
            _isSendingVerification = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(IsVerificationEnabled));
        }
    }

    public string VerificationButtonText => VerificationCountdown > 0 ? $"{VerificationCountdown}秒后重发" : "发送验证码";
    public bool IsVerificationEnabled => !IsSendingVerification && VerificationCountdown == 0;

    private void OnTabButtonClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var tab = button.CommandParameter as string;
        SwitchTab(tab);
    }

    private void SwitchTab(string tab)
    {
        if (tab == "Login")
        {
            LoginPanel.IsVisible = true;
            RegisterPanel.IsVisible = false;
            UpdateTabColors("Login");
        }
        else
        {
            LoginPanel.IsVisible = false;
            RegisterPanel.IsVisible = true;
            UpdateTabColors("Register");
        }
    }

    private void UpdateTabColors(string selectedTab)
    {
        LoginTabButton.BackgroundColor = selectedTab == "Login" ? Color.FromArgb("#4CAF50") : Color.FromArgb("#E0E0E0");
        RegisterTabButton.BackgroundColor = selectedTab == "Register" ? Color.FromArgb("#2196F3") : Color.FromArgb("#E0E0E0");
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        // 获取输入值
        var phone = LoginPhone.Text;
        var password = LoginPassword.Text;
        
        if (string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(password))
        {
            await DisplayAlertAsync("提示", "请输入手机号和密码", "确定");
            return;
        }

        // 模拟登录逻辑
        await DisplayAlertAsync("登录中", "正在验证账号信息...", "确定");
        
        // 这里应该调用真实的API
        // var success = await ApiService.LoginAsync(phone, password);
        bool success = true; // 模拟成功
        
        if (success)
        {
            await DisplayAlertAsync("成功", "登录成功！", "确定");
            // 导航到主页面
            // await Navigation.PushAsync(new MainPage());
        }
        else
        {
            await DisplayAlertAsync("失败", "手机号或密码错误", "确定");
        }
    }

    private async void OnForgotPasswordClicked(object sender, EventArgs e)
    {
        await DisplayAlertAsync("提示", "忘记密码功能待实现", "确定");
    }

    private async void OnWeChatLoginClicked(object sender, EventArgs e)
    {
        await DisplayAlertAsync("第三方登录", "微信登录功能待实现", "确定");
    }

    private async void OnQQLoginClicked(object sender, EventArgs e)
    {
        await DisplayAlertAsync("第三方登录", "QQ登录功能待实现", "确定");
    }

    private async void OnIOSLoginClicked(object sender, EventArgs e)
    {
        await DisplayAlertAsync("第三方登录", "iOS登录功能待实现", "确定");
    }

    private async void OnSendVerificationClicked(object sender, EventArgs e)
    {
        var phone = RegisterPhone.Text;
        
        if (string.IsNullOrWhiteSpace(phone) || phone.Length != 11)
        {
            await DisplayAlertAsync("提示", "请输入正确的手机号", "确定");
            return;
        }

        IsSendingVerification = true;
        
        // 模拟发送验证码
        await Task.Delay(1000);
        
        // 模拟成功发送
        await DisplayAlertAsync("成功", $"验证码已发送到 {phone}", "确定");
        
        // 开始倒计时
        VerificationCountdown = 60;
        IsSendingVerification = false;
        
        // 启动倒计时定时器
        Device.StartTimer(TimeSpan.FromSeconds(1), () =>
        {
            if (VerificationCountdown > 0)
            {
                VerificationCountdown--;
                return true;
            }
            return false;
        });
    }

    private async void OnRegisterNextClicked(object sender, EventArgs e)
    {
        var phone = RegisterPhone.Text;
        var code = RegisterCode.Text;
        var password = RegisterPassword.Text;
        var confirmPassword = RegisterConfirmPassword.Text;
        
        // 验证输入
        if (string.IsNullOrWhiteSpace(phone) || phone.Length != 11)
        {
            await DisplayAlertAsync("提示", "请输入正确的手机号", "确定");
            return;
        }
        
        if (string.IsNullOrWhiteSpace(code) || code.Length != 6)
        {
            await DisplayAlertAsync("提示", "请输入6位验证码", "确定");
            return;
        }
        
        if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
        {
            await DisplayAlertAsync("提示", "密码至少6位", "确定");
            return;
        }
        
        if (password != confirmPassword)
        {
            await DisplayAlertAsync("提示", "两次密码不一致", "确定");
            return;
        }

        // 模拟验证码验证
        if (code != "123456") // 模拟验证码
        {
            await DisplayAlertAsync("失败", "验证码错误", "确定");
            return;
        }

        // 模拟注册逻辑
        await DisplayAlertAsync("注册中", "正在创建账号...", "确定");
        
        // 这里应该调用真实的API
        // var success = await ApiService.RegisterAsync(phone, password, code);
        bool success = true; // 模拟成功
        
        if (success)
        {
            await DisplayAlertAsync("成功", "注册成功！", "确定");
            // 自动切换到登录标签
            SwitchTab("Login");
            LoginPhone.Text = phone;
            RegisterPhone.Text = "";
            RegisterCode.Text = "";
            RegisterPassword.Text = "";
            RegisterConfirmPassword.Text = "";
        }
        else
        {
            await DisplayAlertAsync("失败", "注册失败，请重试", "确定");
        }
    }

    private async void OnWeChatRegisterClicked(object sender, EventArgs e)
    {
        await DisplayAlertAsync("第三方注册", "微信注册功能待实现", "确定");
    }

    private async void OnQQRegisterClicked(object sender, EventArgs e)
    {
        await DisplayAlertAsync("第三方注册", "QQ注册功能待实现", "确定");
    }

    private async void OnIOSRegisterClicked(object sender, EventArgs e)
    {
        await DisplayAlertAsync("第三方注册", "iOS注册功能待实现", "确定");
    }

    // 为了兼容性保留的旧方法
    private async Task DisplayAlertAsync(string title, string message, string cancel)
    {
        await DisplayAlert(title, message, cancel);
    }

    public event PropertyChangedEventHandler PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}