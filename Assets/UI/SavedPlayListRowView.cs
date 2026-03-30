using System;
using UnityEngine;
using UnityEngine.UI;

public class SavedPlayListRowView : MonoBehaviour
{
    [SerializeField] Text labelText;
    [SerializeField] Button openButton;
    [SerializeField] Button deleteButton;

    string _playId;

    public void Bind(PlayManifestEntry entry, Action<string> onOpen, Action<string> onDelete)
    {
        _playId = entry.id;
        var when = new DateTime(entry.updatedUtcTicks, DateTimeKind.Utc).ToLocalTime();
        labelText.text = $"{entry.displayName}\n<size=22><color=#aaaaaa>{when:g}</color></size>";
        labelText.supportRichText = true;

        openButton.onClick.RemoveAllListeners();
        openButton.onClick.AddListener(() => onOpen?.Invoke(_playId));
        deleteButton.onClick.RemoveAllListeners();
        deleteButton.onClick.AddListener(() => onDelete?.Invoke(_playId));
    }
}
