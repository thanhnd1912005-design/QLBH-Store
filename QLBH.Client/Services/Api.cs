using System.Net.Http.Json;
using System.Text.Json;
using QLBH.Domain;
namespace QLBH.Client;

public class Api(HttpClient http)
{
    LoginResult? session;
    public Profile? User => session?.User;
    public string? Notice;
    readonly SemaphoreSlim gate = new(1);
    async Task<HttpResponseMessage> Send(string path, string verb, object? data, string? jwt)
    {
        using var req = new HttpRequestMessage(new HttpMethod(verb), path);
        req.Headers.Add("X-QLBH", "1");
        if (jwt != null) req.Headers.Authorization = new("Bearer", jwt);
        if (data != null) req.Content = JsonContent.Create(data);
        return await http.SendAsync(req);
    }
    public async Task Restore(string? previous = null)
    {
        await gate.WaitAsync();
        try
        {
            if (session?.AccessToken != previous) return;
            using var r = await Send("auth/refresh", "POST", null, null);
            session = r.IsSuccessStatusCode ? await r.Content.ReadFromJsonAsync<LoginResult>() : null;
        }
        finally { gate.Release(); }
    }
    public async Task<HttpResponseMessage> Call(string path, string method = "GET", object? data = null)
    {
        var token = session?.AccessToken;
        var response = await Send(path, method, data, token);
        if ((int)response.StatusCode == 401 && token != null && !path.StartsWith("auth/login"))
        {
            response.Dispose(); await Restore(token); response = await Send(path, method, data, session?.AccessToken);
        }
        if (!response.IsSuccessStatusCode)
        {
            var msg = (int)response.StatusCode switch { 401 => "Sai thông tin đăng nhập hoặc phiên hết hạn.", 403 => "Bạn không có quyền.", 429 => "Vui lòng thử lại sau.", _ => "Kiểm tra lại dữ liệu đã nhập." };
            try { var json = await response.Content.ReadFromJsonAsync<JsonElement>(); if (json.TryGetProperty("detail", out var d)) msg = d.GetString() ?? msg; } catch (JsonException) { }
            response.Dispose(); throw new Exception(msg);
        }
        if (path == "auth/login") session = await response.Content.ReadFromJsonAsync<LoginResult>();
        if (path == "auth/logout") session = null;
        return response;
    }
    public async Task<T> Get<T>(string path)
    {
        using var response = await Call(path); return (await response.Content.ReadFromJsonAsync<T>())!;
    }
}
