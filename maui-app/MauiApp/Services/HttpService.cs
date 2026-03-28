using System.Net;
using System.Text;
using System.Text.Json;

namespace MauiApp.Services;

public interface IHttpService
{
    Task<T> GetAsync<T>(string url, Dictionary<string, string> headers = null, CancellationToken cancellationToken = default);
    Task<T> PostAsync<T>(string url, object data, Dictionary<string, string> headers = null, CancellationToken cancellationToken = default);
    Task<T> PutAsync<T>(string url, object data, Dictionary<string, string> headers = null, CancellationToken cancellationToken = default);
    Task<T> DeleteAsync<T>(string url, Dictionary<string, string> headers = null, CancellationToken cancellationToken = default);
    
    // 带重试的方法
    Task<T> GetWithRetryAsync<T>(string url, int maxRetries = 3, Dictionary<string, string> headers = null, CancellationToken cancellationToken = default);
    Task<T> PostWithRetryAsync<T>(string url, object data, int maxRetries = 3, Dictionary<string, string> headers = null, CancellationToken cancellationToken = default);
    
    // 文件上传
    Task<T> UploadFileAsync<T>(string url, Stream fileStream, string fileName, Dictionary<string, string> formData = null, Dictionary<string, string> headers = null, CancellationToken cancellationToken = default);
}

public class HttpService : IHttpService
{
    private readonly HttpClient _httpClient;
    private readonly ILocalStorageService _localStorageService;
    private readonly ILogger _logger;
    
    public HttpService(HttpClient httpClient = null, ILocalStorageService localStorageService = null)
    {
        _httpClient = httpClient ?? new HttpClient();
        _localStorageService = localStorageService;
        
        // 设置默认超时时间
        _httpClient.Timeout = TimeSpan.FromSeconds(30);
        
        // 设置默认请求头
        _httpClient.DefaultRequestHeaders.Add("User-Agent", "MauiApp/1.0");
        _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
    }
    
    public async Task<T> GetAsync<T>(string url, Dictionary<string, string> headers = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            AddHeaders(request, headers);
            
            var response = await _httpClient.SendAsync(request, cancellationToken);
            await EnsureSuccessStatusCode(response);
            
            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            return DeserializeResponse<T>(content);
        }
        catch (Exception ex)
        {
            LogError("GET", url, ex);
            throw new HttpServiceException($"GET请求失败: {url}", ex);
        }
    }
    
    public async Task<T> PostAsync<T>(string url, object data, Dictionary<string, string> headers = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var json = JsonSerializer.Serialize(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            
            var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = content
            };
            AddHeaders(request, headers);
            
            var response = await _httpClient.SendAsync(request, cancellationToken);
            await EnsureSuccessStatusCode(response);
            
            var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
            return DeserializeResponse<T>(responseContent);
        }
        catch (Exception ex)
        {
            LogError("POST", url, ex);
            throw new HttpServiceException($"POST请求失败: {url}", ex);
        }
    }
    
    public async Task<T> PutAsync<T>(string url, object data, Dictionary<string, string> headers = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var json = JsonSerializer.Serialize(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            
            var request = new HttpRequestMessage(HttpMethod.Put, url)
            {
                Content = content
            };
            AddHeaders(request, headers);
            
            var response = await _httpClient.SendAsync(request, cancellationToken);
            await EnsureSuccessStatusCode(response);
            
            var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
            return DeserializeResponse<T>(responseContent);
        }
        catch (Exception ex)
        {
            LogError("PUT", url, ex);
            throw new HttpServiceException($"PUT请求失败: {url}", ex);
        }
    }
    
    public async Task<T> DeleteAsync<T>(string url, Dictionary<string, string> headers = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Delete, url);
            AddHeaders(request, headers);
            
            var response = await _httpClient.SendAsync(request, cancellationToken);
            await EnsureSuccessStatusCode(response);
            
            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            return DeserializeResponse<T>(content);
        }
        catch (Exception ex)
        {
            LogError("DELETE", url, ex);
            throw new HttpServiceException($"DELETE请求失败: {url}", ex);
        }
    }
    
    public async Task<T> GetWithRetryAsync<T>(string url, int maxRetries = 3, Dictionary<string, string> headers = null, CancellationToken cancellationToken = default)
    {
        var retryCount = 0;
        var lastException = new Exception();
        
        while (retryCount < maxRetries)
        {
            try
            {
                return await GetAsync<T>(url, headers, cancellationToken);
            }
            catch (Exception ex) when (IsTransientError(ex))
            {
                lastException = ex;
                retryCount++;
                
                if (retryCount >= maxRetries)
                    break;
                    
                // 指数退避延迟
                var delay = TimeSpan.FromSeconds(Math.Pow(2, retryCount));
                await Task.Delay(delay, cancellationToken);
                
                LogWarning($"GET请求重试 {retryCount}/{maxRetries}: {url}");
            }
        }
        
        throw new HttpServiceException($"GET请求在{maxRetries}次重试后失败: {url}", lastException);
    }
    
    public async Task<T> PostWithRetryAsync<T>(string url, object data, int maxRetries = 3, Dictionary<string, string> headers = null, CancellationToken cancellationToken = default)
    {
        var retryCount = 0;
        var lastException = new Exception();
        
        while (retryCount < maxRetries)
        {
            try
            {
                return await PostAsync<T>(url, data, headers, cancellationToken);
            }
            catch (Exception ex) when (IsTransientError(ex))
            {
                lastException = ex;
                retryCount++;
                
                if (retryCount >= maxRetries)
                    break;
                    
                // 指数退避延迟
                var delay = TimeSpan.FromSeconds(Math.Pow(2, retryCount));
                await Task.Delay(delay, cancellationToken);
                
                LogWarning($"POST请求重试 {retryCount}/{maxRetries}: {url}");
            }
        }
        
        throw new HttpServiceException($"POST请求在{maxRetries}次重试后失败: {url}", lastException);
    }
    
    public async Task<T> UploadFileAsync<T>(string url, Stream fileStream, string fileName, Dictionary<string, string> formData = null, Dictionary<string, string> headers = null, CancellationToken cancellationToken = default)
    {
        try
        {
            using var content = new MultipartFormDataContent();
            
            // 添加文件
            var fileContent = new StreamContent(fileStream);
            content.Add(fileContent, "file", fileName);
            
            // 添加表单数据
            if (formData != null)
            {
                foreach (var kvp in formData)
                {
                    content.Add(new StringContent(kvp.Value), kvp.Key);
                }
            }
            
            var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = content
            };
            AddHeaders(request, headers);
            
            var response = await _httpClient.SendAsync(request, cancellationToken);
            await EnsureSuccessStatusCode(response);
            
            var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
            return DeserializeResponse<T>(responseContent);
        }
        catch (Exception ex)
        {
            LogError("UPLOAD", url, ex);
            throw new HttpServiceException($"文件上传失败: {url}", ex);
        }
    }
    
    private void AddHeaders(HttpRequestMessage request, Dictionary<string, string> headers)
    {
        if (headers == null)
            return;
            
        foreach (var header in headers)
        {
            request.Headers.Add(header.Key, header.Value);
        }
        
        // 添加认证令牌（如果存在）
        var token = GetAuthToken();
        if (!string.IsNullOrEmpty(token))
        {
            request.Headers.Add("Authorization", $"Bearer {token}");
        }
    }
    
    private async Task EnsureSuccessStatusCode(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
            return;
            
        var statusCode = response.StatusCode;
        var content = await response.Content.ReadAsStringAsync();
        
        // 记录错误响应
        LogError($"HTTP错误 {(int)statusCode} {statusCode}", content);
        
        // 根据状态码抛出不同的异常
        switch (statusCode)
        {
            case HttpStatusCode.BadRequest:
                throw new BadRequestException("请求参数错误", content);
            case HttpStatusCode.Unauthorized:
                throw new UnauthorizedException("未授权访问", content);
            case HttpStatusCode.Forbidden:
                throw new ForbiddenException("访问被禁止", content);
            case HttpStatusCode.NotFound:
                throw new NotFoundException("资源未找到", content);
            case HttpStatusCode.InternalServerError:
                throw new ServerErrorException("服务器内部错误", content);
            case HttpStatusCode.ServiceUnavailable:
                throw new ServiceUnavailableException("服务不可用", content);
            default:
                throw new HttpServiceException($"HTTP错误: {(int)statusCode} {statusCode}", content);
        }
    }
    
    private T DeserializeResponse<T>(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
            return default;
            
        try
        {
            return JsonSerializer.Deserialize<T>(content);
        }
        catch (JsonException ex)
        {
            LogError("JSON反序列化错误", content, ex);
            throw new HttpServiceException("响应数据解析失败", ex);
        }
    }
    
    private bool IsTransientError(Exception ex)
    {
        // 判断是否为暂时性错误（可重试）
        if (ex is HttpServiceException httpEx)
        {
            // 网络超时、连接错误等
            if (httpEx.InnerException is TaskCanceledException || 
                httpEx.InnerException is TimeoutException ||
                httpEx.InnerException is HttpRequestException)
            {
                return true;
            }
        }
        
        // 5xx 服务器错误通常是暂时性的
        if (ex is ServerErrorException || ex is ServiceUnavailableException)
        {
            return true;
        }
        
        return false;
    }
    
    private string GetAuthToken()
    {
        // 从本地存储获取认证令牌
        try
        {
            return _localStorageService?.LoadSetting<string>("auth_token");
        }
        catch
        {
            return null;
        }
    }
    
    private void LogError(string method, string url, Exception ex)
    {
        // 在实际应用中，这里应该使用真正的日志系统
        Console.WriteLine($"[HTTP ERROR] {method} {url}: {ex.Message}");
        
        // 也可以保存到本地存储供调试使用
        _localStorageService?.SaveCache($"http_error_{DateTime.Now.Ticks}", new
        {
            Method = method,
            Url = url,
            Error = ex.Message,
            StackTrace = ex.StackTrace,
            Time = DateTime.Now
        }, TimeSpan.FromDays(7));
    }
    
    private void LogError(string message, string content)
    {
        Console.WriteLine($"[HTTP ERROR] {message}: {content}");
    }
    
    private void LogWarning(string message)
    {
        Console.WriteLine($"[HTTP WARNING] {message}");
    }
}

// 自定义异常类
public class HttpServiceException : Exception
{
    public string ResponseContent { get; }
    
    public HttpServiceException(string message) : base(message) { }
    
    public HttpServiceException(string message, Exception innerException) : base(message, innerException) { }
    
    public HttpServiceException(string message, string responseContent) : base(message)
    {
        ResponseContent = responseContent;
    }
}

public class BadRequestException : HttpServiceException
{
    public BadRequestException(string message, string responseContent = null) : base(message, responseContent) { }
}

public class UnauthorizedException : HttpServiceException
{
    public UnauthorizedException(string message, string responseContent = null) : base(message, responseContent) { }
}

public class ForbiddenException : HttpServiceException
{
    public ForbiddenException(string message, string responseContent = null) : base(message, responseContent) { }
}

public class NotFoundException : HttpServiceException
{
    public NotFoundException(string message, string responseContent = null) : base(message, responseContent) { }
}

public class ServerErrorException : HttpServiceException
{
    public ServerErrorException(string message, string responseContent = null) : base(message, responseContent) { }
}

public class ServiceUnavailableException : HttpServiceException
{
    public ServiceUnavailableException(string message, string responseContent = null) : base(message, responseContent) { }
}

// 日志接口（简化版）
public interface ILogger
{
    void LogError(string message);
    void LogWarning(string message);
    void LogInformation(string message);
}