namespace FisioMobile.ViewModels;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FisioMobile.Application.Features.Diagnostico.CreateDiagnostico.Commands;
using FisioMobile.Application.Features.Diagnostico.DeleteDiagnostico.Commands;
using FisioMobile.Application.Features.Diagnostico.Dtos;
using FisioMobile.Application.Features.Diagnostico.GetDiagnostico.Queries;
using MediatR;
using System.Collections.ObjectModel;

public partial class DiagnosticosViewModel : ObservableObject, IQueryAttributable
{
    private readonly IMediator _mediator;

    [ObservableProperty]
    private ObservableCollection<DiagnosticoDto> diagnosticos = new();

    [ObservableProperty]
    private int pacienteId;

    [ObservableProperty]
    private string patologia = string.Empty;

    [ObservableProperty]
    private int numeroTerapias = 1;

    [ObservableProperty]
    private DateTime fechaAlta = DateTime.Today;

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    [ObservableProperty]
    private bool showAddForm;

    public DiagnosticosViewModel(IMediator mediator)
    {
        _mediator = mediator;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.ContainsKey("PacienteId"))
        {
            PacienteId = (int)query["PacienteId"];
            Task.Run(async () => await LoadDiagnosticos());
        }
    }

    [RelayCommand]
    private async Task LoadDiagnosticos()
    {
        try
        {
            IsLoading = true;
            ErrorMessage = string.Empty;

            var query = new GetDiagnosticoQuery
            {
                PacienteId = PacienteId,
                Page = 1,
                PageSize = 100
            };

            var response = await _mediator.Send(query);
            
            Diagnosticos.Clear();
            if (response.Data != null)
            {
                foreach (var diagnostico in response.Data)
                {
                    Diagnosticos.Add(diagnostico);
                }
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error al cargar diagnósticos: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private void ToggleAddForm()
    {
        ShowAddForm = !ShowAddForm;
        if (!ShowAddForm)
        {
            ResetForm();
        }
    }

    [RelayCommand]
    private async Task AddDiagnostico()
    {
        if (!ValidateFields())
            return;

        try
        {
            IsLoading = true;
            ErrorMessage = string.Empty;

            var command = new CreateDiagnosticoCommand
            {
                PacienteId = PacienteId,
                Patologia = Patologia,
                NumeroTerapias = NumeroTerapias,
                FechaAlta = FechaAlta
            };

            await _mediator.Send(command);
            ResetForm();
            ShowAddForm = false;
            await LoadDiagnosticos();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error al agregar diagnóstico: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task DeleteDiagnostico(DiagnosticoDto diagnostico)
    {
        if (diagnostico == null) return;

        try
        {
            IsLoading = true;
            ErrorMessage = string.Empty;

            var command = new DeleteDiagnosticoCommand
            {
                PacienteId = diagnostico.PacienteId,
                FechaAlta = diagnostico.FechaAlta
            };

            await _mediator.Send(command);
            await LoadDiagnosticos();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error al eliminar diagnóstico: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task NavigateToSesiones(DiagnosticoDto diagnostico)
    {
        var navigationParameter = new Dictionary<string, object>
        {
            { "PacienteId", diagnostico.PacienteId },
            { "FechaAltaDiagnostico", diagnostico.FechaAlta }
        };

        await Shell.Current.GoToAsync("sesiones", navigationParameter);
    }

    private void ResetForm()
    {
        Patologia = string.Empty;
        NumeroTerapias = 1;
        FechaAlta = DateTime.Today;
        ErrorMessage = string.Empty;
    }

    private bool ValidateFields()
    {
        if (string.IsNullOrWhiteSpace(Patologia))
        {
            ErrorMessage = "La patología es requerida";
            return false;
        }

        if (NumeroTerapias <= 0)
        {
            ErrorMessage = "El número de terapias debe ser mayor a 0";
            return false;
        }

        return true;
    }
}
