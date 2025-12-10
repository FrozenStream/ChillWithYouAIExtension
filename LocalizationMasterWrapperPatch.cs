using System;
using Bulbul;
using Bulbul.MasterData;
using HarmonyLib;
using AIExtension;
using TMPro;
[HarmonyPatch(typeof(LocalizationMasterWrapper), "Bind", new Type[]
{
    typeof(TMP_Text),
    typeof(string),
    typeof( GameLanguageType),
    typeof(Func<string, string>)
})]
class LocalizationMasterWrapper_Bind_Patch
{
    static bool Prefix(
        LocalizationMasterWrapper __instance,           // ← 这就是 this
        TMP_Text text,
        string localizeID,
        GameLanguageType language,
        ref Func<string, string> bindBefore,
        ref bool __result
    )
    {
        if (localizeID != Plugin.localizeID) return true;
        LocalizationData data = Plugin.localizationData;
        Plugin.Logger.LogInfo($"LocalizationMasterWrapper Catched!");
        string text2 = __instance.Get(data, language);
        if (bindBefore != null)
        {
            text2 = bindBefore(text2);
        }
        text.SetText(text2, true);
        __result = true;
        return false;
    }
}