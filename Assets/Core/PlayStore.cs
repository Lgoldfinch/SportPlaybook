using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public sealed class PlayStore
{
    public const string ManifestFileName = "manifest.json";

    private readonly string playsDirectory;

    public PlayStore(string playsDirectory)
    {
        this.playsDirectory = playsDirectory;
    }

    public string ManifestPath => Path.Combine(playsDirectory, ManifestFileName);

    public string GetPlayFilePath(string playId)
    {
        return Path.Combine(playsDirectory, $"{playId}.json");
    }

    public void EnsurePlaysDirectory()
    {
        Directory.CreateDirectory(playsDirectory);
    }

    public PlayManifest LoadManifest()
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
            var backupPath = Path.Combine(playsDirectory, $"manifest.corrupt-{DateTime.UtcNow.Ticks}.json");
            File.Move(ManifestPath, backupPath);
            Debug.LogError($"PlayStore: manifest is corrupt, kept a copy at {backupPath}: {e.Message}");
            return new PlayManifest();
        }
    }

    public List<PlayManifestEntry> GetEntriesSortedNewestFirst()
    {
        var m = LoadManifest();
        if (m.entries == null || m.entries.Length == 0)
            return new List<PlayManifestEntry>();

        return m.entries
            .Where(e => e != null && !string.IsNullOrEmpty(e.id))
            .OrderByDescending(e => e.updatedUtcTicks)
            .ToList();
    }

    public string CreateNewPlay(string displayName, long nowUtcTicks)
    {
        EnsurePlaysDirectory();
        var id = Guid.NewGuid().ToString("N");

        var manifest = LoadManifest();
        var list = manifest.entries != null ? new List<PlayManifestEntry>(manifest.entries) : new List<PlayManifestEntry>();
        list.Add(new PlayManifestEntry
        {
            id = id,
            displayName = displayName,
            updatedUtcTicks = nowUtcTicks
        });
        manifest.entries = list.ToArray();
        SaveManifest(manifest);

        var emptyPlay = new PlayData { version = 1, players = new PlayerPlayData[0] };
        File.WriteAllText(GetPlayFilePath(id), JsonUtility.ToJson(emptyPlay, true));

        return id;
    }

    public void UpsertManifestEntry(string id, string displayName, long nowUtcTicks)
    {
        if (string.IsNullOrEmpty(id))
            return;

        var manifest = LoadManifest();
        var list = manifest.entries != null ? new List<PlayManifestEntry>(manifest.entries) : new List<PlayManifestEntry>();
        var idx = list.FindIndex(e => e.id == id);
        if (idx >= 0)
        {
            list[idx].displayName = displayName ?? list[idx].displayName;
            list[idx].updatedUtcTicks = nowUtcTicks;
        }
        else
        {
            list.Add(new PlayManifestEntry { id = id, displayName = displayName ?? "Play", updatedUtcTicks = nowUtcTicks });
        }

        manifest.entries = list.ToArray();
        SaveManifest(manifest);
    }

    public void DeletePlay(string id)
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

    private void SaveManifest(PlayManifest manifest)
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
}
