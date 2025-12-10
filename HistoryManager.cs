using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Android;

namespace AIExtension;

struct HistoryItem
{
    public string message;
    public string role;
}
class HistoryManager
{
    private List<HistoryItem> history { get; }

    public string savePath;

    HistoryManager(string savePath)
    {
        this.savePath = savePath;
        history = JsonUtility.FromJson<List<HistoryItem>>(File.ReadAllText(savePath));
    }

    public void AddHistory(string role, string message)
    {
        history.Add(new HistoryItem() { role = role, message = message });
    }

}