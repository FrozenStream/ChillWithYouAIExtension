using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace AIExtension;

class Utils
{
    public static IReadOnlyList<System.Tuple<string, string>> GetAllNotes()
    {
        var noteList = new List<System.Tuple<string, string>>();
        var Note = Bulbul.SaveDataManager.Instance.NoteData;
        var notelist = Note.NoteList;
        Plugin.Logger.LogInfo($"NoteList count: {notelist.Titles}");
        foreach (var note in notelist.Titles)
            noteList.Add(System.Tuple.Create(note.Value, Note.GetPageData(note.Key).MainText));
        return noteList;
    }

    public static void CopyRectTransform(RectTransform from, RectTransform to)
    {
        to.anchorMin = from.anchorMin;
        to.anchorMax = from.anchorMax;
        to.anchoredPosition = from.anchoredPosition;
        to.sizeDelta = from.sizeDelta;
        to.pivot = from.pivot;
        to.localPosition = from.localPosition;
        to.localRotation = from.localRotation;
        to.localScale = from.localScale;
    }

    public static GameObject copyGameObject(GameObject from, string name)
    {
        var to = Object.Instantiate(from);
        to.transform.SetParent(from.transform.parent);
        to.name = $"IconChat_Button_{MyPluginInfo.PLUGIN_GUID}";
        Plugin.Logger.LogInfo($"Copy IconNote_Button to {to.name}");
        return to;
    }

    public static void LoadNewImage(Image img, string imgName)
    {
        Texture2D tex = new Texture2D(88, 88);
        tex.LoadImage(Plugin.getimg(imgName));
        img.sprite = Sprite.Create(
            tex,
            new Rect(0, 0, tex.width, tex.height),
            new Vector2(0.5f, 0.5f),
            100
        );
    }

}