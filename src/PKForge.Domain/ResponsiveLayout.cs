namespace PKForge.Domain;

/// <summary>Layout families derived from the current available window, not a device model.</summary>
public enum ResponsiveLayoutMode { PortraitPhone, CompactLandscape, WideLandscape }

public static class ResponsiveLayout
{
    /// <summary>Classifies the content area after Android applies system insets.</summary>
    public static ResponsiveLayoutMode Classify(double width, double height)
    {
        if (width <= 0 || height <= 0) return ResponsiveLayoutMode.WideLandscape;
        if (height > width) return ResponsiveLayoutMode.PortraitPhone;
        return width < 900 ? ResponsiveLayoutMode.CompactLandscape : ResponsiveLayoutMode.WideLandscape;
    }

    public static bool UsesStackedInspector(ResponsiveLayoutMode mode) => mode == ResponsiveLayoutMode.PortraitPhone;
    public static int HomeNavigationColumns(ResponsiveLayoutMode mode) => mode == ResponsiveLayoutMode.PortraitPhone ? 2 : 6;

    /// <summary>
    /// Chooses a box-grid cell size that respects the six-column Pokémon box while keeping
    /// touch targets usable. The grid can scroll vertically when the window is short.
    /// </summary>
    public static float BoxCellSize(float availableWidth, float availableHeight, float horizontalPadding = 24, float verticalPadding = 24)
    {
        if (availableWidth <= 0 || availableHeight <= 0) return 0;
        var byWidth = Math.Max(0, availableWidth - horizontalPadding) / 6f;
        var byHeight = Math.Max(0, availableHeight - verticalPadding) / 5f;
        return Math.Min(byWidth, Math.Max(42, byHeight));
    }
}
