using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class PlayLibrary
{
    public const string PlaysFolderName = "Plays";

    private static PlayStore Store =>
        new PlayStore(Path.Combine(Application.persistentDataPath, PlaysFolderName));

    public static string GetPlayFilePath(string playId) => Store.GetPlayFilePath(playId);

    public static void EnsurePlaysDirectory() => Store.EnsurePlaysDirectory();

    public static PlayManifest LoadManifest() => Store.LoadManifest();

    public static List<PlayManifestEntry> GetEntriesSortedNewestFirst() => Store.GetEntriesSortedNewestFirst();

    public static string CreateNewPlay(string displayName) =>
        Store.CreateNewPlay(displayName, DateTime.UtcNow.Ticks);

    public static void UpsertManifestEntry(string id, string displayName) =>
        Store.UpsertManifestEntry(id, displayName, DateTime.UtcNow.Ticks);

    public static void DeletePlay(string id) => Store.DeletePlay(id);
}
