namespace RazorDock.Demo.Components;

internal sealed record GalleryFeature(string Id, string Title, string Description, string Api)
{
    public string Url => Id == "multiwindow" ? "/product-workspace" : $"/features/{Id}";
}

internal static class GalleryFeatures
{
    internal static readonly GalleryFeature[] All =
    [
        new("docking", "Docking & tabs", "Arrange, reorder and resize your workspace.", "Open, Split, Dock, Reorder, Resize, Maximize, Restore"),
        new("floating", "Floating panels", "Move and resize panels inside the workspace.", "Float, SetFloatBounds, Redock"),
        new("autohide", "AutoHide & Pin", "Free up space without closing your tools.", "AutoHide, Pin, AutoHiddenPresentation"),
        new("multiwindow", "MultiWindow", "Detach a panel and move it to another monitor.", "EnableMultiWindow, DockBrowserSession, RazorDockWindow"),
        new("configuration", "Panel configuration", "Choose visible commands independently of capabilities.", "ShowCloseButton, ShowAutoHideButton, CanClose, CanAutoHide"),
        new("persistence", "Layout persistence", "Save and restore workspace topology.", "SaveLayout, LoadLayout"),
        new("appearance", "Appearance & themes", "Explore colors and docking guide styles.", "CSS tokens, DockingGuidePresentation"),
        new("lifecycle", "Panel lifecycle", "Keep component state and control close approval.", "Closing, Closed, CloseAsync"),
        new("playground", "Workspace Playground", "Explore docking, floating, AutoHide and layout persistence together.", "Open, Dock, Float, AutoHide, Pin, SaveLayout, LoadLayout")
    ];
}
