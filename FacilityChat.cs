#region 程序集 Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// D:\SteamLibrary\steamapps\common\Chill with You Lo-Fi Story\Chill With You_Data\Managed\Assembly-CSharp.dll
// Decompiled with ICSharpCode.Decompiler 9.1.0.7988
#endregion

using AIExtension;
using UnityEngine;

public class FacilityChat : MonoBehaviour
{
    private enum MainState
    {
        Idle,
        EditPageTitleText,
        EditPageMainText
    }

    // [Inject]
    // private NoteService _noteService;

    private MainState _mainState;

    public ChatUI _chatUI;

    public void Setup()
    {
        _chatUI.Setup(this);
        // _noteService.AddSelectPageUIForSaveData();
        // _noteService.SelectFirstPage();
        Deactivate();
    }

    public void UpdateFacility()
    {
        switch (_mainState)
        {
            case MainState.Idle:
                _chatUI.UpdateUI();
                break;
            case MainState.EditPageTitleText:
            case MainState.EditPageMainText:
                break;
        }
    }

    public bool IsActive()
    {
        return _chatUI.IsActive();
    }

    public void Activate()
    {
        Plugin.Logger.LogInfo("Activate FacilityChat");
        _chatUI.Activate();
    }

    public void Deactivate()
    {
        Plugin.Logger.LogInfo("Deactivate FacilityChat");
       _chatUI.Deactivate();
    }

    public void InitializePosition()
    {
        _chatUI.InitializePosition();
    }
}