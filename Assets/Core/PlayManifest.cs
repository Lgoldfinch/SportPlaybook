using System;

[Serializable]
public class PlayManifestEntry
{
    public string id;
    public string displayName;
    public long updatedUtcTicks;
}

[Serializable]
public class PlayManifest
{
    public PlayManifestEntry[] entries = Array.Empty<PlayManifestEntry>();
}
