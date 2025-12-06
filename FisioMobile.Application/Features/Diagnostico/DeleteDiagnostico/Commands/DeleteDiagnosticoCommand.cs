namespace FisioMobile.Application.Features.Diagnostico.DeleteDiagnostico.Commands;

using FisioMobile.Application.Features.Diagnostico.DeleteDiagnostico.Dtos;
using MediatR;

public class DeleteDiagnosticoCommand: DeleteDiagnosticoDto, IRequest<Unit>;