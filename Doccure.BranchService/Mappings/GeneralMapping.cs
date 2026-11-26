using AutoMapper;
using Doccure.BranchService.Dtos;
using Doccure.BranchService.Entities;

namespace Doccure.BranchService.Mappings;

public sealed class GeneralMapping:Profile
{
    public GeneralMapping()
    {
        CreateMap<Branch, CreateBranchDto>().ReverseMap();
        CreateMap<Branch, ResultBranchDto>().ReverseMap();
        CreateMap<Branch, UpdateBranchDto>().ReverseMap();
        CreateMap<Branch, GetBranchByIdDto>().ReverseMap();


    }
}
