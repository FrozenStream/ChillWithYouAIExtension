using System.IO;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Bulbul.MasterData;
using System.Threading.Tasks;
using BepInEx.Configuration;

namespace AIExtension;



[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    internal static new ManualLogSource Logger;
    static string path = Paths.PluginPath;

    static string imgPath = Path.Combine(Paths.PluginPath, "img");

    static string history_path = Paths.PluginPath + "chatHistory.json";
    public const int UI_ID = 20251225;

    public static LocalizationData localizationData = new();
    public static string localizeID = MyPluginInfo.PLUGIN_GUID;

    private static ConfigEntry<string> configModelName, configApiKey, configModelURL;

    private void Awake()
    {
        configModelName = Config.Bind("AI", "ModelName", "", "Model Name you want to use, it should be provided by the URL");
        configApiKey = Config.Bind("AI", "ApiKey", "", "API Key you want to use");
        configModelURL = Config.Bind("AI", "ModelURL", "", "the sorce of the model, you can find it in the model's page");
        DoPatching();
        // Plugin startup logic
        Logger = base.Logger;
        Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");
        Logger.LogInfo(Directory.GetCurrentDirectory());
        Logger.LogInfo(path);

        registerLocalization();
    }

    public static async void requestAI(string message)
    {
        try
        {
            var client = new AIClient(configModelName.Value, configApiKey.Value, configModelURL.Value);
            Logger.LogInfo("开始发送请求到阿里云AI...");
            var result = await client.CompleteChat(message);
            Logger.LogInfo("请求完成");

            // 将结果写入文件
            string filePath = Path.Combine(Directory.GetCurrentDirectory(), "AI_Response.txt");
            await File.WriteAllTextAsync(filePath, result);

            Logger.LogInfo($"[ASSISTANT]: {result}");
            Logger.LogInfo($"AI响应已保存到文件: {filePath}");
        }
        catch (System.Exception ex)
        {
            Logger.LogError($"执行AI请求时发生异常: {ex}");
        }
    }



    private static void registerLocalization()
    {
        localizationData.ID = $"Localizing_{MyPluginInfo.PLUGIN_GUID}";
        localizationData.Ja = "AI";
        localizationData.En = "AI";
        localizationData.ZhHans = "AI";
        localizationData.ZhHant = "AI";
        localizationData.Pt = "AI";
        localizationData.Voice = "AI";
    }

    public static void DoPatching()
    {
        var harmony = new Harmony("com.example.patch"); // 唯一标识符
        harmony.PatchAll(); // 自动扫描程序集内补丁
        Harmony.DEBUG = true;
    }


    public static byte[] getimg(string fileName)
    {
        return File.ReadAllBytes(Path.Combine(imgPath, fileName));
    }
}





