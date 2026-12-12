namespace Doccure.ReviewService.Dtos.ReviewDtos;

public sealed record CreateReviewDto(string DoctorId,
                                     string UserId,
                                     string UserName,
                                     string UserImageUrl,
                                     string Comment,
                                     int Rating,
                                     bool Recommend);
