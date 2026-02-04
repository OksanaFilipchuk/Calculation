using AutoMapper;
using WebApplication.Models;
using WebApplication.DTO;

public class ComputationProfile : Profile
{
    public ComputationProfile()
    {
        CreateMap<ComputationModel, ComputationDTO>();

        CreateMap<ComputationDTO, ComputationModel>()
                      .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                      .ForMember(dest => dest.EditedAt, opt => opt.Ignore());
    }
}
