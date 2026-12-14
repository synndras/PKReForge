using PKForge.Domain;
using Xunit;

namespace PKForge.Domain.Tests;

public sealed class ResponsiveLayoutTests
{
    [Theory]
    [InlineData(720, 1600, ResponsiveLayoutMode.PortraitPhone, 2)]
    [InlineData(1080, 2400, ResponsiveLayoutMode.PortraitPhone, 2)]
    [InlineData(1280, 800, ResponsiveLayoutMode.WideLandscape, 6)]
    [InlineData(1920, 1080, ResponsiveLayoutMode.WideLandscape, 6)]
    public void Classifies_requested_window_sizes(double width, double height, ResponsiveLayoutMode expected, int columns)
    {
        var mode = ResponsiveLayout.Classify(width, height);
        Assert.Equal(expected, mode);
        Assert.Equal(columns, ResponsiveLayout.HomeNavigationColumns(mode));
    }

    [Fact]
    public void Box_cells_are_sized_from_both_window_dimensions()
    {
        Assert.Equal(116, ResponsiveLayout.BoxCellSize(720, 1600));
        Assert.Equal(155.2f, ResponsiveLayout.BoxCellSize(1280, 800), 1);
    }
}
