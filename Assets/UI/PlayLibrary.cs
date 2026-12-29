using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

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

public static class PlayLibrary
{
    public const string PlaysFolderName = "Plays";
    public const string ManifestFileName = "manifest.json";

    public static string PlaysDirectory =>
        Path.Combine(Application.persistentDataPath, PlaysFolderName);

    public static string ManifestPath =>
        Path.Combine(PlaysDirectory, ManifestFileName);

    public static string GetPlayFilePath(string playId)
    {
        return Path.Combine(PlaysDirectory, $"{playId}.json");
    }

    public static void EnsurePlaysDirectory()
    {
        Directory.CreateDirectory(PlaysDirectory);
    }

    public static PlayManifest LoadManifest()
    {
        EnsurePlaysDirectory();
        if (!File.Exists(ManifestPath))
            return new PlayManifest();

        try
        {
            var json = File.ReadAllText(ManifestPath);
            var m = JsonUtility.FromJson<PlayManifest>(json);
            return m ?? new PlayManifest();
        }
        catch (ArgumentException e)
        {
            var backupPath = Path.Combine(PlaysDirectory, $"manifest.corrupt-{DateTime.UtcNow.Ticks}.json");
            File.Move(ManifestPath, backupPath);
            Debug.LogError($"PlayLibrary: manifest is corrupt, kept a copy at {backupPath}: {e.Message}");
            return new PlayManifest();
        }
    }

    public static void SaveManifest(PlayManifest manifest)
    {
        EnsurePlaysDirectory();
        var json = JsonUtility.ToJson(manifest, true);
        var tempPath = ManifestPath + ".tmp";
        File.WriteAllText(tempPath, json);

        if (File.Exists(ManifestPath))
            File.Replace(tempPath, ManifestPath, null);
        else
            File.Move(tempPath, ManifestPath);
    }

    public static List<PlayManifestEntry> GetEntriesSortedNewestFirst()
    {
        var m = LoadManifest();
        if (m.entries == null || m.entries.Length == 0)
            return new List<PlayManifestEntry>();

        return m.entries
            .Where(e => e != null && !string.IsNullOrEmpty(e.id))
            .OrderByDescending(e => e.updatedUtcTicks)
            .ToList();
    }

    public static string CreateNewPlay(string displayName)
    {
        EnsurePlaysDirectory();
        var id = Guid.NewGuid().ToString("N");
        var now = DateTime.UtcNow.Ticks;

        var manifest = LoadManifest();
        var list = manifest.entries != null ? new List<PlayManifestEntry>(manifest.entries) : new List<PlayManifestEntry>();
        list.Add(new PlayManifestEntry
        {
            id = id,
            displayName = displayName,
            updatedUtcTicks = now
        });
        manifest.entries = list.ToArray();
        SaveManifest(manifest);

        var emptyPlay = new PlayData { version = 1, players = new PlayerPlayData[0] };
        File.WriteAllText(GetPlayFilePath(id), JsonUtility.ToJson(emptyPlay, true));

        return id;
    }

    public static void UpsertManifestEntry(string id, string displayName)
    {
        if (string.IsNullOrEmpty(id))
            return;

        var manifest = LoadManifest();
        var list = manifest.entries != null ? new List<PlayManifestEntry>(manifest.entries) : new List<PlayManifestEntry>();
        var now = DateTime.UtcNow.Ticks;
        var idx = list.FindIndex(e => e.id == id);
        if (idx >= 0)
        {
            list[idx].displayName = displayName ?? list[idx].displayName;
            list[idx].updatedUtcTicks = now;
        }
        else
        {
            list.Add(new PlayManifestEntry { id = id, displayName = displayName ?? "Play", updatedUtcTicks = now });
        }

        manifest.entries = list.ToArray();
        SaveManifest(manifest);
    }

    public static void DeletePlay(string id)
    {
        if (string.IsNullOrEmpty(id))
            return;

        var path = GetPlayFilePath(id);
        if (File.Exists(path))
            File.Delete(path);

        var manifest = LoadManifest();
        if (manifest.entries == null || manifest.entries.Length == 0)
            return;

        var list = new List<PlayManifestEntry>(manifest.entries);
        list.RemoveAll(e => e.id == id);
        manifest.entries = list.ToArray();
        SaveManifest(manifest);
    }
}
