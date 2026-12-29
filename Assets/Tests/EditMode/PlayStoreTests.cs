using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class PlayStoreTests
{
    private string directory;
    private PlayStore store;

    [SetUp]
    public void SetUp()
    {
        directory = Path.Combine(Path.GetTempPath(), $"SportPlaybookTests-{Guid.NewGuid():N}");
        store = new PlayStore(directory);
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(directory))
            Directory.Delete(directory, true);
    }

    [Test]
    public void CreatedPlayIsListedAndHasReadableFile()
    {
        var id = store.CreateNewPlay("Lineout move", 100);

        var entry = store.GetEntriesSortedNewestFirst().Single();
        Assert.That(entry.id, Is.EqualTo(id));
        Assert.That(entry.displayName, Is.EqualTo("Lineout move"));
        Assert.That(entry.updatedUtcTicks, Is.EqualTo(100));

        var play = JsonUtility.FromJson<PlayData>(File.ReadAllText(store.GetPlayFilePath(id)));
        Assert.That(play.version, Is.EqualTo(1));
        Assert.That(play.players, Is.Empty);
    }

    [Test]
    public void EntriesAreSortedNewestFirst()
    {
        store.CreateNewPlay("Middle", 200);
        store.CreateNewPlay("Oldest", 100);
        store.CreateNewPlay("Newest", 300);

        var names = store.GetEntriesSortedNewestFirst().Select(e => e.displayName);

        Assert.That(names, Is.EqualTo(new[] { "Newest", "Middle", "Oldest" }));
    }

    [Test]
    public void UpsertUpdatesExistingEntryWithoutDuplicating()
    {
        var id = store.CreateNewPlay("Before", 100);

        store.UpsertManifestEntry(id, "After", 200);

        var entry = store.GetEntriesSortedNewestFirst().Single();
        Assert.That(entry.id, Is.EqualTo(id));
        Assert.That(entry.displayName, Is.EqualTo("After"));
        Assert.That(entry.updatedUtcTicks, Is.EqualTo(200));
    }

    [Test]
    public void DeleteRemovesOnlyTheChosenPlay()
    {
        var deletedId = store.CreateNewPlay("Delete me", 100);
        var keptId = store.CreateNewPlay("Keep me", 200);

        store.DeletePlay(deletedId);

        Assert.That(File.Exists(store.GetPlayFilePath(deletedId)), Is.False);
        Assert.That(File.Exists(store.GetPlayFilePath(keptId)), Is.True);
        Assert.That(store.GetEntriesSortedNewestFirst().Single().id, Is.EqualTo(keptId));
    }

    [Test]
    public void MissingManifestGivesEmptyList()
    {
        Assert.That(store.GetEntriesSortedNewestFirst(), Is.Empty);
    }

    [Test]
    public void CorruptManifestIsBackedUpAndLogged()
    {
        const string corruptJson = "{ not json";
        store.EnsurePlaysDirectory();
        File.WriteAllText(store.ManifestPath, corruptJson);
        LogAssert.Expect(LogType.Error, new Regex("manifest is corrupt"));

        var entries = store.GetEntriesSortedNewestFirst();

        Assert.That(entries, Is.Empty);
        Assert.That(File.Exists(store.ManifestPath), Is.False);
        var backup = Directory.GetFiles(directory, "manifest.corrupt-*.json").Single();
        Assert.That(File.ReadAllText(backup), Is.EqualTo(corruptJson));
    }
}
