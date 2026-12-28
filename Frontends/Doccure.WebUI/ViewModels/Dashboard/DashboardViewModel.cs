namespace Doccure.WebUI.ViewModels.Dashboard;

public sealed class DashboardViewModel
{
    public string RoleLabel { get; init; } = string.Empty;
    public string Heading { get; init; } = "Gösterge Paneli";
    public string Greeting { get; init; } = string.Empty;
    public bool IsAdmin { get; init; }
    public bool IsDoctor { get; init; }
    public bool IsPatient { get; init; }
    public bool HasDataWarnings { get; init; }
    public string? DataWarningMessage { get; init; }

    public int AppointmentCount { get; init; }
    public int TodayAppointmentCount { get; init; }
    public int UpcomingAppointmentCount { get; init; }
    public int PendingAppointmentCount { get; init; }
    public int DoctorCount { get; init; }
    public int PatientCount { get; init; }
    public int OrderCount { get; init; }
    public decimal OrderTotal { get; init; }
    public int WaitingQueueCount { get; init; }
    public int CalledQueueCount { get; init; }
    public string? CurrentPatientName { get; init; }
    public int? CurrentQueueNumber { get; init; }
    public int PrescriptionCount { get; init; }
    public int CartItemCount { get; init; }
    public decimal CartTotal { get; init; }

    public IReadOnlyList<DashboardAppointmentItem> Appointments { get; init; } = [];
    public IReadOnlyList<DashboardOrderItem> Orders { get; init; } = [];
    public IReadOnlyList<DashboardPrescriptionItem> Prescriptions { get; init; } = [];
}

public sealed class DashboardAppointmentItem
{
    public int AppointmentId { get; init; }
    public DateTime AppointmentDate { get; init; }
    public string DoctorName { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public decimal Price { get; init; }
}

public sealed class DashboardOrderItem
{
    public int OrderId { get; init; }
    public DateTime OrderDate { get; init; }
    public string PatientName { get; init; } = string.Empty;
    public decimal TotalPrice { get; init; }
    public string Status { get; init; } = string.Empty;
}

public sealed class DashboardPrescriptionItem
{
    public int PrescriptionId { get; init; }
    public int AppointmentId { get; init; }
    public DateTime CreatedDate { get; init; }
    public int MedicineCount { get; init; }
}
