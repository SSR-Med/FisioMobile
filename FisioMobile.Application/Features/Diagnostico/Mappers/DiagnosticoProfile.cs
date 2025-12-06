namespace FisioMobile.Application.Features.Diagnostico.Mappers;

using AutoMapper;
using FisioMobile.Application.Features.Diagnostico.CreateDiagnostico.Commands;
using FisioMobile.Application.Features.Diagnostico.Dtos;
using FisioMobile.Application.Features.Sesion.Dtos;
using System.Text.Json;
using DiagnosticoEntity = FisioMobile.Core.Entities.Diagnostico;

public class DiagnosticoProfile : Profile
{
    public DiagnosticoProfile()
    {
        CreateMap<DiagnosticoEntity, DiagnosticoDto>()
            .ForMember(dest => dest.Patologia, opt => opt.MapFrom(src => src.Patalogia))
            .ForMember(dest => dest.NumeroTerapias, opt => opt.MapFrom(src => src.NumeroTerapias))
            .ForMember(dest => dest.FechaAlta, opt => opt.MapFrom(src => src.FechaAlta))
            .ForMember(dest => dest.Sesiones, opt => opt.MapFrom(src => 
                JsonSerializer.Deserialize<IEnumerable<SesionDto>>(src.Sesion.GetRawText())));

        CreateMap<DiagnosticoDto, DiagnosticoEntity>()
            .ForMember(dest => dest.Patalogia, opt => opt.MapFrom(src => src.Patologia))
            .ForMember(dest => dest.NumeroTerapias, opt => opt.MapFrom(src => src.NumeroTerapias))
            .ForMember(dest => dest.FechaAlta, opt => opt.MapFrom(src => src.FechaAlta))
            .ForMember(dest => dest.Sesion, opt => opt.MapFrom(src => 
                JsonDocument.Parse(JsonSerializer.Serialize(src.Sesiones ?? Enumerable.Empty<SesionDto>())).RootElement))
            .ForMember(dest => dest.Id, opt => opt.Ignore());

        CreateMap<CreateDiagnosticoCommand, DiagnosticoEntity>()
            .ForMember(dest => dest.PacienteId, opt => opt.MapFrom(src => src.PacienteId))
            .ForMember(dest => dest.Patalogia, opt => opt.MapFrom(src => src.Patologia))
            .ForMember(dest => dest.NumeroTerapias, opt => opt.MapFrom(src => src.NumeroTerapias))
            .ForMember(dest => dest.FechaAlta, opt => opt.MapFrom(src => src.FechaAlta))
            .ForMember(dest => dest.Sesion, opt => opt.MapFrom(src => JsonDocument.Parse("[]").RootElement))
            .ForMember(dest => dest.Id, opt => opt.Ignore());
    }
}
