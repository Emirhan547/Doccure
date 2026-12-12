namespace Doccure.ReviewService.Dtos.ReviewDtos;

public sealed record GetByIdReviewDto(string ReviewId,
                                      string DoctorId,
                                      string UserId,
                                      string UserName,
                                      string UserImageUrl,
                                      string Comment,
                                      int Rating,
                                      bool Recommend,
                                      int LikeCount,
                                      DateTime CreatedDate,
                                      bool Status);
