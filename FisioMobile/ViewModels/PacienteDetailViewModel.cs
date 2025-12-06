namespace FisioMobile.ViewModels;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FisioMobile.Application.Features.Paciente.CreatePaciente.Commands;
using FisioMobile.Application.Features.Paciente.GetAllPaciente.Queries;
using FisioMobile.Application.Features.Paciente.UpdatePaciente.Commands;
using MediatR;

public partial class PacienteDetailViewModel : ObservableObject, IQueryAttributable
{
    private readonly IMediator _mediator;

    [ObservableProperty]
    private long pacienteId;

    [ObservableProperty]
    private string tipoDocumento = string.Empty;

    [ObservableProperty]
    private string numeroDocumento = string.Empty;

    [ObservableProperty]
    private DateTime fechaNacimiento = DateTime.Today;

    [ObservableProperty]
    private string nombre = string.Empty;

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    [ObservableProperty]
    private bool isEditMode;

    public PacienteDetailViewModel(IMediator mediator)
    {
        _mediator = mediator;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.ContainsKey("PacienteId"))
        {
            PacienteId = (long)query["PacienteId"];
            IsEditMode = PacienteId > 0;
            
            if (IsEditMode)
            {
                Task.Run(async () => await LoadPaciente());
            }
        }
    }

    [RelayCommand]
    private async Task LoadPaciente()
    {
        if (PacienteId <= 0) return;

        try
        {
            IsLoading = true;
            ErrorMessage = string.Empty;

            var query = new GetAllPacienteQuery
            {
                Id = PacienteId,
                Page = 1,
                PageSize = 1
            };

            var response = await _mediator.Send(query);
            
            if (response.Data != null && response.Data.Any())
            {
                var paciente = response.Data.First();
                TipoDocumento = paciente.TipoDocumento;
                NumeroDocumento = paciente.NumeroDocumento;
                FechaNacimiento = paciente.FechaNacimiento;
                Nombre = paciente.Nombre;
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error al cargar paciente: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task SavePaciente()
    {
        if (!ValidateFields())
            return;

        try
        {
            IsLoading = true;
            ErrorMessage = string.Empty;

            if (IsEditMode)
            {
                var command = new UpdatePacienteCommand
                {
                    Id = PacienteId,
                    TipoDocumento = TipoDocumento,
                    NumeroDocumento = NumeroDocumento,
                    FechaNacimiento = FechaNacimiento,
                    Nombre = Nombre
                };

                await _mediator.Send(command);
            }
            else
            {
                var command = new CreatePacienteCommand
                {
                    TipoDocumento = TipoDocumento,
                    NumeroDocumento = NumeroDocumento,
                    FechaNacimiento = FechaNacimiento,
                    Nombre = Nombre
                };

                await _mediator.Send(command);
            }

            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error al guardar paciente: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task Cancel()
    {
        await Shell.Current.GoToAsync("..");
    }

    private bool ValidateFields()
    {
        if (string.IsNullOrWhiteSpace(TipoDocumento))
        {
            ErrorMessage = "El tipo de documento es requerido";
            return false;
        }

        if (string.IsNullOrWhiteSpace(NumeroDocumento))
        {
            ErrorMessage = "El número de documento es requerido";
            return false;
        }

        if (string.IsNullOrWhiteSpace(Nombre))
        {
            ErrorMessage = "El nombre es requerido";
            return false;
        }

        if (FechaNacimiento > DateTime.Today)
        {
            ErrorMessage = "La fecha de nacimiento no puede ser futura";
            return false;
        }

        return true;
    }
}
