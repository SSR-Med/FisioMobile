namespace FisioMobile.Application.Features.Diagnostico.CreateDiagnostico.Commands;

using FisioMobile.Application.Features.Diagnostico.CreateDiagnostico.Dtos;
using MediatR;

public class CreateDiagnosticoCommand: CreateDiagnosticoDto, IRequest<Unit>;