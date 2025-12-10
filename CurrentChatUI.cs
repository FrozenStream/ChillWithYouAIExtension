using AIExtension;
using R3;
using TMPro;
using UnityEngine;

// Token: 0x0200007F RID: 127
public class CurrentChatUI : MonoBehaviour
{
    // Token: 0x06000500 RID: 1280 RVA: 0x00013670 File Offset: 0x00011870
    public void Setup()
    {
        var note = base.transform.Find("Note");
        
        var top = note.Find("Title InputField (TMP)").gameObject;
        var next = note.Find("InputField (TMP)").gameObject;
        top.name = "InputField (TMP)";
        next.name = "History (TMP)";
        _inputField = top.GetComponent<TMP_InputField>();
        _historyField = next.GetComponent<TMP_InputField>();

        _chatService = MManager._chatService;

		this._historyField.readOnly = true;
        
        this._inputField.OnEndEditAsObservable().Subscribe(delegate (string text)
        {
            this._chatService.SubmitInput(text);
            this._inputField.text = "";
			Plugin.Logger.LogInfo("Text edited.");
        }).AddTo(this);
        
    }

    private ChatService _chatService;

    private TMP_InputField _inputField;

    private TMP_InputField _historyField;
}