namespace FisioMobile.Application.Features.Paciente.Mappers;

using AutoMapper;
using FisioMobile.Application.Features.Paciente.CreatePaciente.Commands;
using FisioMobile.Application.Features.Paciente.Dtos;
using PacienteEntity = FisioMobile.Core.Entities.Paciente;

public class PacienteProfile : Profile
{
    public PacienteProfile()
    {
        CreateMap<PacienteEntity, PacienteDto>()
            .ForMember(dest => dest.TipoDocumento, opt => opt.MapFrom(src => src.TipoDocumento))
            .ForMember(dest => dest.NumeroDocumento, opt => opt.MapFrom(src => src.NumeroDocumento))
            .ForMember(dest => dest.FechaNacimiento, opt => opt.MapFrom(src => src.FechaNacimiento))
            .ForMember(dest => dest.Nombre, opt => opt.MapFrom(src => src.Nombre.ToUpper().Trim()))
            .ForMember(dest => dest.Diagnosticos, opt => opt.Ignore());

        CreateMap<CreatePacienteCommand, PacienteEntity>()
            .ForMember(dest => dest.TipoDocumento, opt => opt.MapFrom(src => src.TipoDocumento))
            .ForMember(dest => dest.NumeroDocumento, opt => opt.MapFrom(src => src.NumeroDocumento))
            .ForMember(dest => dest.FechaNacimiento, opt => opt.MapFrom(src => src.FechaNacimiento))
            .ForMember(dest => dest.Nombre, opt => opt.MapFrom(src => src.Nombre.ToUpper().Trim()));

    }
}
