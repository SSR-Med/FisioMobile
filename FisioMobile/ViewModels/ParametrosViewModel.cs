namespace FisioMobile.ViewModels;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FisioMobile.Application.Features.Parametro.CreateParametro.Commands;
using FisioMobile.Application.Features.Parametro.DeleteParametro.Commands;
using FisioMobile.Application.Features.Parametro.GetAllParametro.Queries;
using FisioMobile.Core.Entities;
using MediatR;
using System.Collections.ObjectModel;
using System.Text.Json;

public partial class ParametrosViewModel : ObservableObject
{
    private readonly IMediator _mediator;

    [ObservableProperty]
    private ObservableCollection<Parametro> parametros = new();

    [ObservableProperty]
    private string selectedKey = "tipo_documento";

    [ObservableProperty]
    private string newValue = string.Empty;

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    public ParametrosViewModel(IMediator mediator)
    {
        _mediator = mediator;
    }

    [RelayCommand]
    private async Task LoadParametros()
    {
        try
        {
            IsLoading = true;
            ErrorMessage = string.Empty;

            var query = new GetAllParametroQuery
            {
                Key = SelectedKey
            };

            var response = await _mediator.Send(query);
            
            Parametros.Clear();
            if (response.Data != null)
            {
                foreach (var parametro in response.Data)
                {
                    Parametros.Add(parametro);
                }
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error al cargar parámetros: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task AddParametro()
    {
        if (string.IsNullOrWhiteSpace(NewValue))
        {
            ErrorMessage = "El valor no puede estar vacío";
            return;
        }

        try
        {
            IsLoading = true;
            ErrorMessage = string.Empty;

            var command = new CreateParametroCommand
            {
                Key = SelectedKey,
                Parametro = NewValue
            };

            await _mediator.Send(command);
            NewValue = string.Empty;
            await LoadParametros();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error al agregar parámetro: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task DeleteParametro(Parametro parametro)
    {
        if (parametro == null) return;

        try
        {
            IsLoading = true;
            ErrorMessage = string.Empty;

            // Extract the value from JsonElement
            string value = parametro.Value.GetString() ?? string.Empty;

            var command = new DeleteParametroCommand
            {
                Key = parametro.Key,
                Parametro = value
            };

            await _mediator.Send(command);
            await LoadParametros();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error al eliminar parámetro: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task ChangeKey(string key)
    {
        SelectedKey = key;
        await LoadParametros();
    }
}
