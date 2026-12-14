namespace FinalExam.Helpers;

public static class BookingStatuses
{
    public const string Pending = "pending";
    public const string Approved = "approved";
    public const string Completed = "completed";
    public const string Cancelled = "cancelled";

    public static readonly string[] All = [Pending, Approved, Completed, Cancelled];
}
