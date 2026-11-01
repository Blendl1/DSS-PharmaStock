namespace PharmaStock.Application.Common;

/// <summary>
/// Records that still have history (supplies, batches) are deactivated instead of deleted.
/// </summary>
public record DeleteResult(bool Deleted, bool Deactivated, string Message)
{
    public static DeleteResult Removed(string what) => new(true, false, $"{what} was deleted.");

    public static DeleteResult DeactivatedInstead(string what) =>
        new(false, true, $"{what} has history in the system, so it was deactivated instead of deleted.");
}
