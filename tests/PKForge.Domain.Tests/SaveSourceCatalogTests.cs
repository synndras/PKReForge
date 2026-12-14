using PKForge.Domain;
using Xunit;

namespace PKForge.Domain.Tests;

public sealed class SaveSourceCatalogTests
{
    [Fact]
    public void NewSourceIdsAppendWithoutChangingPersistedEmulatorIds()
    {
        Assert.Equal(0, (int)EmulatorKind.RetroArch);
        Assert.Equal(9, (int)EmulatorKind.CitraMmj);
        Assert.Equal(10, (int)EmulatorKind.LinkedFile);
        Assert.Equal(13, (int)EmulatorKind.PokeDaisy);
        Assert.Equal(14, (int)EmulatorKind.ValhallNative);
        Assert.Equal(15, (int)EmulatorKind.Fulldex);
        Assert.Equal(16, (int)EmulatorKind.ManualFolder);
    }

    [Fact]
    public void ValhallNativeDoesNotAdvertiseDirectWrites()
    {
        var source = SaveSourceCatalog.Get(EmulatorKind.ValhallNative);

        Assert.Equal("Valhall Native", source.DisplayName);
        Assert.Equal(SaveSourceType.NativeLauncher, source.Type);
        Assert.Equal(SaveAccessMode.ReadOnly, source.AccessMode);
        Assert.False(source.SupportsBackup);
        Assert.False(source.SupportsImport);
        Assert.False(source.SupportsExport);
    }

    [Fact]
    public void FulldexAndManualFolderAreDistinctProviders()
    {
        var fulldex = SaveSourceCatalog.Get(EmulatorKind.Fulldex);
        var manual = SaveSourceCatalog.Get(EmulatorKind.ManualFolder);

        Assert.Equal(SaveSourceType.NativeLauncher, fulldex.Type);
        Assert.Equal(SaveSourceType.ManualFolder, manual.Type);
        Assert.NotEqual(fulldex.Id, manual.Id);
    }

    [Fact]
    public void SaveAccessModeDefaultsToBackwardCompatibleReadWrite()
    {
        var save = new DetectedSave("id", "game.sav", "Game", EmulatorKind.RetroArch, false, null);

        Assert.Equal(SaveAccessMode.ReadWrite, save.AccessMode);
    }
}
