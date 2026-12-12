namespace Doccure.ReviewService.Dtos.ReviewDtos;

public sealed record ResultReviewDto(string ReviewId,
                                     string DoctorId,
                                     string UserName,
                                     string UserImageUrl,
                                     string Comment,
                                     int Rating,
                                     bool Recommend,
                                     int LikeCount,
                                     DateTime CreatedDate);
