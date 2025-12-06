namespace FisioMobile.ViewModels;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FisioMobile.Application.Features.Paciente.CreatePaciente.Commands;
using FisioMobile.Application.Features.Paciente.DeletePaciente.Commands;
using FisioMobile.Application.Features.Paciente.Dtos;
using FisioMobile.Application.Features.Paciente.GetAllPaciente.Queries;
using FisioMobile.Application.Features.Paciente.UpdatePaciente.Commands;
using MediatR;
using System.Collections.ObjectModel;

public partial class PacientesViewModel : ObservableObject
{
    private readonly IMediator _mediator;

    [ObservableProperty]
    private ObservableCollection<PacienteDto> pacientes = new();

    [ObservableProperty]
    private string searchNombre = string.Empty;

    [ObservableProperty]
    private string searchTipoDocumento = string.Empty;

    [ObservableProperty]
    private string searchNumeroDocumento = string.Empty;

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    [ObservableProperty]
    private int currentPage = 1;

    [ObservableProperty]
    private int totalPages = 1;

    [ObservableProperty]
    private int totalRecords;

    public PacientesViewModel(IMediator mediator)
    {
        _mediator = mediator;
    }

    [RelayCommand]
    private async Task LoadPacientes()
    {
        try
        {
            IsLoading = true;
            ErrorMessage = string.Empty;

            var query = new GetAllPacienteQuery
            {
                Page = CurrentPage,
                PageSize = 10,
                Nombre = string.IsNullOrWhiteSpace(SearchNombre) ? null : SearchNombre,
                TipoDocumento = string.IsNullOrWhiteSpace(SearchTipoDocumento) ? null : SearchTipoDocumento,
                NumeroDocumento = string.IsNullOrWhiteSpace(SearchNumeroDocumento) ? null : SearchNumeroDocumento
            };

            var response = await _mediator.Send(query);
            
            Pacientes.Clear();
            if (response.Data != null)
            {
                foreach (var paciente in response.Data)
                {
                    Pacientes.Add(paciente);
                }
            }

            TotalRecords = response.TotalRecords;
            TotalPages = (int)Math.Ceiling((double)TotalRecords / 10);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error al cargar pacientes: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task Search()
    {
        CurrentPage = 1;
        await LoadPacientes();
    }

    [RelayCommand]
    private async Task NextPage()
    {
        if (CurrentPage < TotalPages)
        {
            CurrentPage++;
            await LoadPacientes();
        }
    }

    [RelayCommand]
    private async Task PreviousPage()
    {
        if (CurrentPage > 1)
        {
            CurrentPage--;
            await LoadPacientes();
        }
    }

    [RelayCommand]
    private async Task DeletePaciente(long id)
    {
        try
        {
            IsLoading = true;
            ErrorMessage = string.Empty;

            var command = new DeletePacienteCommand { Id = id };
            await _mediator.Send(command);
            await LoadPacientes();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error al eliminar paciente: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task NavigateToDetail(long? pacienteId)
    {
        var navigationParameter = new Dictionary<string, object>
        {
            { "PacienteId", pacienteId ?? 0 }
        };

        await Shell.Current.GoToAsync("pacientedetail", navigationParameter);
    }

    [RelayCommand]
    private async Task NavigateToCreate()
    {
        await NavigateToDetail(null);
    }
}
