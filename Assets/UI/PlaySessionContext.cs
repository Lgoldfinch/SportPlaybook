using UnityEngine;

/// <summary>
/// Carries the active play identity across scenes (Home → RugbyPitch).
/// </summary>
public static class PlaySessionContext
{
    public static string ActivePlayId { get; set; }
    public static string DisplayName { get; set; }
    public static string PendingLoadJson { get; set; }

    public static void Clear()
    {
        ActivePlayId = null;
        DisplayName = null;
        PendingLoadJson = null;
    }

    public static void BeginNewPlay(string playId, string displayName)
    {
        ActivePlayId = playId;
        DisplayName = displayName;
        PendingLoadJson = null;
    }

    public static void BeginLoadPlay(string playId, string displayName, string json)
    {
        ActivePlayId = playId;
        DisplayName = displayName;
        PendingLoadJson = json;
    }
}
