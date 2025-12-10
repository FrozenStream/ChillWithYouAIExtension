using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System;

namespace AIExtension;

public class AIClient
{
    private static readonly HttpClient httpClient = new HttpClient();
    private readonly string _model;
    private readonly string _apiKey;

    private readonly string _apiUrl;

    public AIClient(string model, string apiKey, string apiUrl)
    {
        _model = model;
        _apiKey = apiKey;
        _apiUrl = apiUrl;
    }

    public async Task<string> CompleteChat(string userMessage)
    {
        string jsonContent = $@"{{
                ""model"": ""{_model}"",
                ""messages"": [
                    {{
                        ""role"": ""system"",
                        ""content"": ""You are a helpful assistant.""
                    }},
                    {{
                        ""role"": ""user"",
                        ""content"": ""{userMessage}""
                    }}
                ]
            }}";

        try
        {
            string result = await SendPostRequestAsync(_apiUrl, jsonContent);

            // 记录原始响应内容以便调试
            Plugin.Logger.LogInfo($"Raw API Response: {result}");

            using JsonDocument doc = JsonDocument.Parse(result);
            JsonElement root = doc.RootElement;

            if (root.TryGetProperty("choices", out JsonElement choices) &&
                choices.GetArrayLength() > 0)
            {
                JsonElement firstChoice = choices[0];
                if (firstChoice.TryGetProperty("message", out JsonElement message) &&
                    message.TryGetProperty("content", out JsonElement content))
                {
                    return content.GetString();
                }
            }

            return "无法解析响应内容";
        }
        catch (Exception ex)
        {
            Plugin.Logger.LogError($"请求发生异常: {ex.Message}");
            return $"请求发生异常: {ex.Message}";
        }
    }

    private async Task<string> SendPostRequestAsync(string url, string jsonContent)
    {
        try
        {
            using (var content = new StringContent(jsonContent, Encoding.UTF8, "application/json"))
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                Plugin.Logger.LogInfo($"Sending request to: {url}");
                Plugin.Logger.LogInfo($"Request content: {jsonContent}");

                HttpResponseMessage response = await httpClient.PostAsync(url, content);

                Plugin.Logger.LogInfo($"Response status: {response.StatusCode}");

                if (response.IsSuccessStatusCode)
                {
                    string responseContent = await response.Content.ReadAsStringAsync();
                    Plugin.Logger.LogInfo($"Response content: {responseContent}");
                    return responseContent;
                }
                else
                {
                    string errorContent = await response.Content.ReadAsStringAsync();
                    Plugin.Logger.LogInfo($"Error content: {errorContent}");
                    return $"请求失败: {response.StatusCode}, 错误内容: {errorContent}";
                }
            }
        }
        catch (Exception ex)
        {
            Plugin.Logger.LogError($"Exception in SendPostRequestAsync: {ex}");
            return $"请求发送异常: {ex.Message}";
        }
    }
}
