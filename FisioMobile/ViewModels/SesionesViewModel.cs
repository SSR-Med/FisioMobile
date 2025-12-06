namespace FisioMobile.ViewModels;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FisioMobile.Application.Features.Sesion.ConfirmSesion.Commands;
using FisioMobile.Application.Features.Sesion.CreateSesion.Commands;
using FisioMobile.Application.Features.Sesion.DeleteSesion.Commands;
using FisioMobile.Application.Features.Sesion.Dtos;
using FisioMobile.Application.Features.Sesion.GetSesion.Queries;
using MediatR;
using System.Collections.ObjectModel;

public partial class SesionesViewModel : ObservableObject, IQueryAttributable
{
    private readonly IMediator _mediator;

    [ObservableProperty]
    private ObservableCollection<SesionDto> sesiones = new();

    [ObservableProperty]
    private ObservableCollection<CalendarDay> calendarDays = new();

    [ObservableProperty]
    private int pacienteId;

    [ObservableProperty]
    private DateTime fechaAltaDiagnostico;

    [ObservableProperty]
    private DateTime selectedDate = DateTime.Today;

    [ObservableProperty]
    private DateTime currentMonth = DateTime.Today;

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    [ObservableProperty]
    private bool showAddForm;

    [ObservableProperty]
    private DateTime newSesionFecha = DateTime.Today;

    public SesionesViewModel(IMediator mediator)
    {
        _mediator = mediator;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.ContainsKey("PacienteId") && query.ContainsKey("FechaAltaDiagnostico"))
        {
            PacienteId = (int)query["PacienteId"];
            FechaAltaDiagnostico = (DateTime)query["FechaAltaDiagnostico"];
            Task.Run(async () => await LoadSesiones());
        }
    }

    [RelayCommand]
    private async Task LoadSesiones()
    {
        try
        {
            IsLoading = true;
            ErrorMessage = string.Empty;

            var query = new GetSesionQuery
            {
                DiagnosticoSesion = new DiagnosticoSesionDto
                {
                    PacienteId = PacienteId,
                    FechaAltaDiagnostico = FechaAltaDiagnostico
                },
                Page = 1,
                PageSize = 1000
            };

            var response = await _mediator.Send(query);
            
            Sesiones.Clear();
            if (response.Data != null)
            {
                foreach (var sesion in response.Data)
                {
                    Sesiones.Add(sesion);
                }
            }

            GenerateCalendar();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error al cargar sesiones: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private void GenerateCalendar()
    {
        CalendarDays.Clear();

        var firstDayOfMonth = new DateTime(CurrentMonth.Year, CurrentMonth.Month, 1);
        var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
        var startDayOfWeek = (int)firstDayOfMonth.DayOfWeek;

        // Add empty days for the start of the month
        for (int i = 0; i < startDayOfWeek; i++)
        {
            CalendarDays.Add(new CalendarDay { IsEmpty = true });
        }

        // Add all days of the month
        for (int day = 1; day <= lastDayOfMonth.Day; day++)
        {
            var date = new DateTime(CurrentMonth.Year, CurrentMonth.Month, day);
            var sesion = Sesiones.FirstOrDefault(s => s.FechaInicio.Date == date.Date);

            CalendarDays.Add(new CalendarDay
            {
                Date = date,
                Day = day,
                IsEmpty = false,
                HasSesion = sesion != null,
                IsConfirmed = sesion?.Confirmacion ?? false,
                IsToday = date.Date == DateTime.Today
            });
        }
    }

    [RelayCommand]
    private async Task PreviousMonth()
    {
        CurrentMonth = CurrentMonth.AddMonths(-1);
        GenerateCalendar();
    }

    [RelayCommand]
    private async Task NextMonth()
    {
        CurrentMonth = CurrentMonth.AddMonths(1);
        GenerateCalendar();
    }

    [RelayCommand]
    private void SelectDay(CalendarDay day)
    {
        if (day.IsEmpty) return;
        SelectedDate = day.Date;
    }

    [RelayCommand]
    private void ToggleAddForm()
    {
        ShowAddForm = !ShowAddForm;
    }

    [RelayCommand]
    private async Task AddSesion()
    {
        try
        {
            IsLoading = true;
            ErrorMessage = string.Empty;

            var command = new CreateSesionCommand
            {
                PacienteId = PacienteId,
                FechaAltaDiagnostico = FechaAltaDiagnostico,
                FechaInicio = NewSesionFecha,
                Confirmacion = false
            };

            await _mediator.Send(command);
            ShowAddForm = false;
            await LoadSesiones();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error al agregar sesión: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task ToggleConfirmSesion(DateTime fechaInicio)
    {
        try
        {
            IsLoading = true;
            ErrorMessage = string.Empty;

            var sesion = Sesiones.FirstOrDefault(s => s.FechaInicio.Date == fechaInicio.Date);
            if (sesion == null) return;

            var command = new ConfirmSessionCommand
            {
                PacienteId = PacienteId,
                FechaAltaDiagnostico = FechaAltaDiagnostico,
                FechaInicio = fechaInicio,
                Confirmacion = !(sesion.Confirmacion ?? false)
            };

            await _mediator.Send(command);
            await LoadSesiones();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error al confirmar sesión: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task DeleteSesion(DateTime fechaInicio)
    {
        try
        {
            IsLoading = true;
            ErrorMessage = string.Empty;

            var command = new DeleteSesionCommand
            {
                PacienteId = PacienteId,
                FechaAltaDiagnostico = FechaAltaDiagnostico,
                FechaInicio = fechaInicio
            };

            await _mediator.Send(command);
            await LoadSesiones();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error al eliminar sesión: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }
}

public partial class CalendarDay : ObservableObject
{
    [ObservableProperty]
    private DateTime date;

    [ObservableProperty]
    private int day;

    [ObservableProperty]
    private bool isEmpty;

    [ObservableProperty]
    private bool hasSesion;

    [ObservableProperty]
    private bool isConfirmed;

    [ObservableProperty]
    private bool isToday;
}
