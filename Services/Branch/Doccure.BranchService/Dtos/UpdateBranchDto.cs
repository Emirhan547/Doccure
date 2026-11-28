namespace Doccure.BranchService.Dtos;

public sealed record UpdateBranchDto(string BranchId,
                                     string BranchName,
                                     string Description,
                                     string ImageUrl,
                                     bool Status
                                     //string BranchCode,
                                     //int DoctorCount,
                                     //int MonthlyAppointmentCount,
                                     //int BedCount,
                                     //decimal Rating,
                                     //int OccupancyRate,
                                     //string ThemeColor
                                     );

