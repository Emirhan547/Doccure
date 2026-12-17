namespace Doccure.QueueService.Hubs;

public static class QueueHubGroups
{
    public const string Admins = "role:Admin";

    public static string User(string userId) => $"user:{userId}";
    public static string Patient(string patientId) => $"patient:{patientId}";
    public static string Doctor(string doctorId) => $"doctor:{doctorId}";
    public static string Branch(string branchId) => $"branch:{branchId}";
}
