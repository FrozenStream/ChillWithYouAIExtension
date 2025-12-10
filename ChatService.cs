using System;
using System.Threading.Tasks;
using Bulbul;
using AIExtension;
using R3;

// Token: 0x02000031 RID: 49
public class ChatService : IDisposable
{


    public Observable<string> OnSubmitText
    {
        get
        {
            return this._submitText;
        }
    }
    public Observable<Unit> OnCloseNote
    {
        get
        {
            return this._onCloseNote;
        }
    }
    public Observable<Unit> OnEndEditNote
    {
        get
        {
            return this._onEndEditNote;
        }
    }
    public bool IsFinishedInitialize
    {
        get
        {
            return this._isFinishedInitialize;
        }
    }

    public void Dispose()
    {
    }

    public PageDataV2 GetPageSaveData(ulong pageID)
    {
        return SaveDataManager.Instance.NoteData.GetPageData(pageID);
    }

    public string GetPageTitle(ulong pageID)
    {
        string result;
        if (SaveDataManager.Instance.NoteData.NoteList.Titles.TryGetValue(pageID, out result))
        {
            return result;
        }
        return string.Empty;
    }

    public void SubmitInput(string inputText)
    {
        this._submitText.OnNext(inputText);
        _ = Task.Run(async () => Plugin.requestAI(inputText));
    }


    public void CloseNote()
    {
        this._onCloseNote.OnNext(Unit.Default);
    }

    private SystemSeService _systemSeService;

    private Subject<string> _submitText = new Subject<string>();

    private Subject<Unit> _onCloseNote = new Subject<Unit>();

    private Subject<Unit> _onEndEditNote = new Subject<Unit>();

    private bool _isFinishedInitialize;
}
