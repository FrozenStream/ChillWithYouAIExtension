using Bulbul;
using HarmonyLib;
using UnityEngine;

namespace AIExtension;

[HarmonyPatch(typeof(ChangeOrderService), "BringToFront")]      // 目标类型
public static class ChangeOrderService_BringToFront_Patch
{
    public static Transform _chattransform;
    public static void Postfix(ChangeOrderService.OrderItemType itemType)
    {
        Plugin.Logger.LogInfo($"{itemType} {(int)itemType}");
        if ((int)itemType == Plugin.UI_ID)
        {
            Transform transform = _chattransform;
            if (transform != null)
            {
                transform.SetAsLastSibling();
                Plugin.Logger.LogInfo("ChangeOrderService_BringToFront_Patch.Postfix Catch chat UI");
            }
        }
    }
}
