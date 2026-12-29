using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Home / landing page: create a named play, list saved plays, open or delete. UI is authored in the scene; this script wires data and actions.
/// </summary>
public class LandingPageController : MonoBehaviour
{
    [SerializeField] string pitchSceneName = "RugbyPitch";
    [SerializeField] InputField playNameInput;
    [SerializeField] GameObject playNameError;
    [SerializeField] Button createPlayButton;
    [SerializeField] RectTransform savedPlaysContent;
    [SerializeField] SavedPlayListRowView rowPrefab;

    void Awake()
    {
        if (createPlayButton != null)
            createPlayButton.onClick.AddListener(OnCreateNewPlay);

        playNameInput.onValueChanged.AddListener(_ => playNameError.SetActive(false));
    }

    void OnEnable()
    {
        RefreshPlayList();
    }

    public void RefreshPlayList()
    {
        if (savedPlaysContent == null || rowPrefab == null)
            return;

        for (int i = savedPlaysContent.childCount - 1; i >= 0; i--)
            Destroy(savedPlaysContent.GetChild(i).gameObject);

        foreach (var e in PlayLibrary.GetEntriesSortedNewestFirst())
        {
            var row = Instantiate(rowPrefab, savedPlaysContent);
            row.Bind(e, OnOpenPlay, OnDeletePlay);
        }
    }

    void OnCreateNewPlay()
    {
        var raw = playNameInput != null ? playNameInput.text : "";
        var name = SanitizePlayName(raw);
        if (string.IsNullOrEmpty(name))
        {
            playNameError.SetActive(true);
            return;
        }

        var id = PlayLibrary.CreateNewPlay(name);
        PlaySessionContext.BeginNewPlay(id, name);
        SceneManager.LoadScene(pitchSceneName);
    }

    void OnOpenPlay(string id)
    {
        var path = PlayLibrary.GetPlayFilePath(id);
        if (!System.IO.File.Exists(path))
        {
            Debug.LogWarning("Play file missing.");
            RefreshPlayList();
            return;
        }

        var json = System.IO.File.ReadAllText(path);
        var manifest = PlayLibrary.LoadManifest();
        string displayName = id;
        if (manifest.entries != null)
        {
            foreach (var e in manifest.entries)
            {
                if (e != null && e.id == id)
                {
                    displayName = e.displayName;
                    break;
                }
            }
        }

        PlaySessionContext.BeginLoadPlay(id, displayName, json);
        SceneManager.LoadScene(pitchSceneName);
    }

    void OnDeletePlay(string id)
    {
        PlayLibrary.DeletePlay(id);
        if (PlaySessionContext.ActivePlayId == id)
            PlaySessionContext.Clear();
        RefreshPlayList();
    }

    static string SanitizePlayName(string raw)
    {
        if (raw == null)
            return null;
        var t = raw.Trim();
        if (t.Length > 80)
            t = t.Substring(0, 80);
        return t;
    }
}
