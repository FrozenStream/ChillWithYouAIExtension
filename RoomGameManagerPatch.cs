using Bulbul;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace AIExtension;

public static class MManager
{
    public static RoomGameManager roomGameManager = null;

    public static SystemSeService _systemSeService = null;
    public static FacilityChat _facilityChat;

    public static ChatService _chatService;
    public static void OnClickButtonFacilityChat()
    {
        Plugin.Logger.LogInfo("OnClickButtonFacilityNote");
        if (roomGameManager.IsCanUseFacility())
        {
            if (_facilityChat.IsActive())
            {
                _systemSeService.PlayCancel();
                _facilityChat.Deactivate();
            }
            else
            {
                _systemSeService.PlayClick();
                _facilityChat.Activate();
            }
        }
    }

}

[HarmonyPatch(typeof(RoomGameManager), "Awake")]
public static class RoomGameManager_Awake_Patch     //初始化UI复制
{
    public static void Prefix(RoomGameManager __instance)
    {
        MManager.roomGameManager = __instance;
        if (MManager.roomGameManager != null) Plugin.Logger.LogInfo($"RoomGameManager Catched!");
        var SystemSeServiceValue = AccessTools.FieldRefAccess<RoomGameManager, SystemSeService>("_systemSeService");
        MManager._systemSeService = SystemSeServiceValue(__instance);
        if (MManager._systemSeService != null) Plugin.Logger.LogInfo($"SystemSeService Catched!");

        // 复制IconNote_Button
        var IconNote_Button = GameObject.Find("IconNote_Button");
        string name =  $"IconChat_Button_{MyPluginInfo.PLUGIN_GUID}";
        var IconChat_Button = Utils.copyGameObject(IconNote_Button, name);

        // 置换贴图
        Image img;
        img = IconChat_Button.transform.Find("IconDeactivemage").GetComponent<Image>();
        Utils.LoadNewImage(img, "deactivate.png");
        img = IconChat_Button.transform.Find("IconActiveImage").GetComponent<Image>();
        Utils.LoadNewImage(img, "activate.png");

        // 重定向Button
        Button button = IconChat_Button.GetComponent<Button>();
        HoldButtonAnimation holdButtonAnimation = IconChat_Button.GetComponent<HoldButtonAnimation>();
        Object.DestroyImmediate(holdButtonAnimation);
        Object.DestroyImmediate(button);
        button = IconChat_Button.AddComponent<Button>();
        holdButtonAnimation = IconChat_Button.AddComponent<HoldButtonAnimation>();
        button.onClick.AddListener(MManager.OnClickButtonFacilityChat);

        // 重设置tooltip
        var tooltip = IconChat_Button.GetComponent<TooltipTarget>();
        tooltip.SetContentLocalizeID(Plugin.localizeID);

        // 创建FacilityChat
        var facilityNoteObj = GameObject.Find("FacilityNote");
        var facilityChatObj = new GameObject($"FacilityChat_{MyPluginInfo.PLUGIN_GUID}");
        facilityChatObj.transform.parent = facilityNoteObj.transform.parent;
        var facilityChat = facilityChatObj.transform.gameObject.AddComponent<FacilityChat>();
        MManager._facilityChat = facilityChat;
        Plugin.Logger.LogInfo($"Copy FacilityNote to {facilityChat.name}");

        // 复制UI_FacilityNote, UI_FacilityNote初始为deactive, 不能直接find
        var parent = GameObject.Find("ChangeOrderObjects");
        var UI_FacilityNote = parent.transform.Find("UI_FacilityNote").gameObject;
        name = $"UI_FacilityChat_{MyPluginInfo.PLUGIN_GUID}";
        var UI_FacilityChat = Utils.copyGameObject(UI_FacilityNote, name);

        // 处理UI_FacilityChat
        //设置 UI_FacilityChat -> rectTransform
        Utils.CopyRectTransform(UI_FacilityNote.GetComponent<RectTransform>(), UI_FacilityChat.GetComponent<RectTransform>());
        //删除 UI_FacilityChat部分子Object
        Object.Destroy(UI_FacilityChat.transform.Find("AddPageButtonUI").gameObject);
        Object.Destroy(UI_FacilityChat.transform.Find("SelectNotes").gameObject);
        //删除组件 UI_FacilityChat -> selectPageListUI 
        Object.Destroy(UI_FacilityChat.GetComponent<SelectPageListUI>());
        //删除 UI_FacilityChat -> NoteUI
        var noteUI = UI_FacilityChat.GetComponent<NoteUI>();
        Object.Destroy(noteUI);
        //添加 UI_FacilityChat -> ChatUI
        var chatUI = UI_FacilityChat.AddComponent<ChatUI>();
        chatUI._systemSeService = MManager._systemSeService;
        chatUI._changeOrderService = GameObject.Find("ChangeOrderObjects").GetComponent<ChangeOrderService>();
        chatUI._facilityOpenButton = IconChat_Button.GetComponent<InteractableUI>();
        //将FacilityChat指向ChatUI
        facilityChat._chatUI = chatUI;
        Plugin.Logger.LogInfo($"FacilityChat.chatUI = {MManager._facilityChat._chatUI.name}");
        //ChangeOrderOnClick指向新的OrderItemType
        Traverse.Create(chatUI.GetComponent<ChangeOrderOnClick>()).Field("_itemType").SetValue(Plugin.UI_ID);
        Traverse.Create(chatUI.GetComponent<ChangeOrderOnClick>()).Field("_changeOrderService").SetValue(parent.GetComponent<ChangeOrderService>());
        //ChangeOrderService获取新的UI_FacilityNote transform
        ChangeOrderService_BringToFront_Patch._chattransform = UI_FacilityChat.transform;
        //draggableUI指向ChatUI
        var DragRect = chatUI.transform.Find("DragRectObject").GetComponent<RectTransform>();
        Utils.CopyRectTransform(noteUI.transform.Find("DragRectObject").GetComponent<RectTransform>(), DragRect);
        Traverse.Create(chatUI.GetComponentInChildren<DraggableUI>()).Field("_dragObjectRect").SetValue(DragRect);
        //注册关闭按钮
        var note_close_button = noteUI.transform.Find("CloseButtonUI").GetComponent<Button>();
        note_close_button.onClick.AddListener(facilityChat.Deactivate);
        //去除currentPageUI,添加currentChatUI
        var currentPageUI = UI_FacilityChat.GetComponent<CurrentPageUI>();
        Object.Destroy(currentPageUI);
        var currentChatUI = UI_FacilityChat.AddComponent<CurrentChatUI>();
        //创建ChatService
        var chatService = new ChatService();
        MManager._chatService = chatService;
        chatUI._currentChatUI = currentChatUI;


    }
}



[HarmonyPatch(typeof(RoomGameManager), "Initialize")]
public static class RoomGameManager_Initialize_Patch
{
    public static void Postfix()
    {
        MManager._facilityChat.Setup();
    }
}
