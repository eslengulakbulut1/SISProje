using AutoMapper;
using VAR = SISVarliklar;

namespace SISWebServisleri.DTOs.AutoMapper;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<VAR.Hasta, HastaDTO>();
    }
}
