namespace RazorDock.Demo.Components;

public sealed class ProductDraft
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Text { get; set; } = "";
}
