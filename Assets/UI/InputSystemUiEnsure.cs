using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// Removes legacy <see cref="StandaloneInputModule"/> (uses UnityEngine.Input) and ensures
/// <see cref="InputSystemUIInputModule"/> on the same GameObject as <see cref="EventSystem"/>.
/// Safe to call multiple times.
/// </summary>
public static class InputSystemUiEnsure
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterSceneCallbacks()
    {
        SceneManager.sceneLoaded += (_, __) => Apply();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void AfterFirstSceneLoaded()
    {
        Apply();
    }

    /// <summary>Strip legacy modules and wire Input System UI module; refresh EventSystem module lists.</summary>
    public static void Apply()
    {
        var standalones = Object.FindObjectsByType<StandaloneInputModule>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        for (var i = 0; i < standalones.Length; i++)
        {
            var sim = standalones[i];
            if (sim == null)
                continue;
            Object.DestroyImmediate(sim);
        }

        var eventSystems = Object.FindObjectsByType<EventSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        for (var i = 0; i < eventSystems.Length; i++)
        {
            var es = eventSystems[i];
            if (es == null)
                continue;
            var go = es.gameObject;
            if (go.GetComponent<BaseInputModule>() == null)
            {
                var ui = go.AddComponent<InputSystemUIInputModule>();
                ui.AssignDefaultActions();
            }

            var inputModule = go.GetComponent<InputSystemUIInputModule>();
            if (inputModule != null)
                inputModule.enabled = true;

            es.enabled = true;
            es.UpdateModules();
        }
    }
}
