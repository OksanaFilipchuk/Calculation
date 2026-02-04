using AutoMapper;
using WebApplication.Models;
using WebApplication.DTO;

namespace WebApplication.AutoMappers;

public class SessionModelProfile : Profile
{
    public SessionModelProfile()
    {
        CreateMap<SessionModel, SessionDTO>();

        CreateMap<SessionDTO, SessionModel>()
                      .ForMember(dest => dest.NextPosition, opt => opt.Ignore());
    }
    
}
