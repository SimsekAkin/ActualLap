namespace MyWebStore.Models.ViewModel;

/// <summary>
/// Model for the global error page.
/// </summary>
public class ErrorViewModel
{
    public string? RequestId { get; set; } // Trace identifier for support/debugging.

    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId); // Helper flag for conditional rendering.
}
