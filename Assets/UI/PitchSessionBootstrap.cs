using System.Collections;
using UnityEngine;

/// <summary>
/// Ensures pending play JSON is applied after PlayerMenuScript has populated players.
/// </summary>
public class PitchSessionBootstrap : MonoBehaviour
{
    private IEnumerator Start()
    {
        yield return null;

        var saveLoad = FindAnyObjectByType<PlaybookSaveLoad>();
        if (saveLoad == null)
        {
            var go = new GameObject("PlaybookSaveLoad");
            saveLoad = go.AddComponent<PlaybookSaveLoad>();
        }

        if (string.IsNullOrEmpty(PlaySessionContext.PendingLoadJson))
            yield break;

        saveLoad.LoadPlayFromJson(PlaySessionContext.PendingLoadJson);
        PlaySessionContext.PendingLoadJson = null;
    }
}
