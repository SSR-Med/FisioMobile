# FisioMobile - Aplicación Móvil

## Descripción

Aplicación móvil para la gestión de pacientes, diagnósticos y sesiones de fisioterapia, desarrollada con .NET MAUI.

## Arquitectura

### Capas del Proyecto

1. **FisioMobile (UI Layer)**

    - ViewModels con MVVM usando CommunityToolkit.Mvvm
    - Views en XAML
    - Value Converters para binding
    - Navegación con Shell

2. **FisioMobile.Application (Business Logic)**

    - Comandos y Queries usando MediatR (CQRS pattern)
    - Handlers para procesar las operaciones
    - DTOs para transferencia de datos
    - AutoMapper para mapeo de entidades

3. **FisioMobile.Core (Domain Layer)**

    - Entidades del dominio
    - Excepciones personalizadas
    - Constantes y configuraciones

4. **FisioMobile.Infrastructure (Data Layer)**
    - DbContext con Entity Framework Core
    - Repository Pattern
    - Unit of Work
    - Configuraciones de entidades

## Funcionalidades Implementadas

### 1. Gestión de Parámetros

-   **Página**: `ParametrosPage`
-   **ViewModel**: `ParametrosViewModel`
-   **Funciones**:
    -   Ver tipos de documento y patologías
    -   Agregar nuevos parámetros
    -   Eliminar parámetros existentes
    -   Cambiar entre tipo_documento y patologia

### 2. Gestión de Pacientes

-   **Páginas**: `PacientesPage`, `PacienteDetailPage`
-   **ViewModels**: `PacientesViewModel`, `PacienteDetailViewModel`
-   **Funciones**:
    -   Listar pacientes con paginación
    -   Buscar pacientes por nombre, tipo y número de documento
    -   Crear nuevos pacientes
    -   Editar pacientes existentes
    -   Eliminar pacientes

### 3. Gestión de Diagnósticos

-   **Página**: `DiagnosticosPage`
-   **ViewModel**: `DiagnosticosViewModel`
-   **Funciones**:
    -   Listar diagnósticos de un paciente
    -   Agregar nuevos diagnósticos
    -   Eliminar diagnósticos
    -   Navegar a las sesiones del diagnóstico

### 4. Gestión de Sesiones con Calendario

-   **Página**: `SesionesPage`
-   **ViewModel**: `SesionesViewModel`
-   **Funciones**:
    -   Visualizar sesiones en calendario mensual
    -   Navegar entre meses
    -   Agregar nuevas sesiones
    -   Confirmar/desconfirmar sesiones
    -   Eliminar sesiones
    -   Leyenda visual:
        -   Azul claro: Día actual
        -   Amarillo: Sesión pendiente
        -   Verde: Sesión confirmada

## Uso de MediatR

La aplicación **NO utiliza Services tradicionales**. En su lugar, utiliza **MediatR** directamente desde los ViewModels para aprovechar los handlers ya existentes en la capa Application:

```csharp
// Ejemplo en ViewModel
var command = new CreatePacienteCommand
{
    TipoDocumento = TipoDocumento,
    NumeroDocumento = NumeroDocumento,
    FechaNacimiento = FechaNacimiento,
    Nombre = Nombre
};

await _mediator.Send(command);
```

### Comandos y Queries Disponibles

#### Parámetros

-   `GetAllParametroQuery`: Obtener parámetros
-   `CreateParametroCommand`: Crear parámetro
-   `DeleteParametroCommand`: Eliminar parámetro

#### Pacientes

-   `GetAllPacienteQuery`: Obtener pacientes (con paginación y filtros)
-   `CreatePacienteCommand`: Crear paciente
-   `UpdatePacienteCommand`: Actualizar paciente
-   `DeletePacienteCommand`: Eliminar paciente

#### Diagnósticos

-   `GetDiagnosticoQuery`: Obtener diagnósticos
-   `CreateDiagnosticoCommand`: Crear diagnóstico
-   `DeleteDiagnosticoCommand`: Eliminar diagnóstico

#### Sesiones

-   `GetSesionQuery`: Obtener sesiones
-   `CreateSesionCommand`: Crear sesión
-   `ConfirmSessionCommand`: Confirmar/desconfirmar sesión
-   `DeleteSesionCommand`: Eliminar sesión

## Navegación

La aplicación usa Shell Navigation con las siguientes rutas:

-   `parametros`: Página de parámetros
-   `pacientes`: Lista de pacientes
-   `pacientedetail`: Detalle/edición de paciente (con parámetro PacienteId)
-   `diagnosticos`: Lista de diagnósticos (con parámetro PacienteId)
-   `sesiones`: Calendario de sesiones (con parámetros PacienteId y FechaAltaDiagnostico)

## Configuración

### Dependencias NuGet

-   `Microsoft.Maui.Controls`
-   `Microsoft.Extensions.Configuration.Json`
-   `CommunityToolkit.Mvvm` (para MVVM)
-   `CommunityToolkit.Maui` (para controles adicionales)
-   `MediatR` (heredado de Application)
-   `AutoMapper` (heredado de Application)
-   `Microsoft.EntityFrameworkCore.Sqlite` (heredado de Infrastructure)

### appsettings.json

```json
{
    "ConnectionStrings": {
        "DefaultConnection": "Data Source=fisiomobile.db"
    },
    "ParametroConfig": {
        "Patologia": "patalogia",
        "Documento": "documento"
    }
}
```

## Estructura de Archivos

```
FisioMobile/
├── Views/
│   ├── ParametrosPage.xaml/cs
│   ├── PacientesPage.xaml/cs
│   ├── PacienteDetailPage.xaml/cs
│   ├── DiagnosticosPage.xaml/cs
│   └── SesionesPage.xaml/cs
├── ViewModels/
│   ├── ParametrosViewModel.cs
│   ├── PacientesViewModel.cs
│   ├── PacienteDetailViewModel.cs
│   ├── DiagnosticosViewModel.cs
│   └── SesionesViewModel.cs
├── Converters/
│   └── ValueConverters.cs
├── App.xaml/cs
├── AppShell.xaml/cs
├── MauiProgram.cs
└── appsettings.json
```

## Próximos Pasos

1. Restaurar paquetes NuGet:

    ```powershell
    dotnet restore
    ```

2. Compilar el proyecto:

    ```powershell
    dotnet build
    ```

3. Ejecutar en Android:
    ```powershell
    dotnet build -t:Run -f net10.0-android
    ```

## Notas Importantes

-   La base de datos SQLite se crea automáticamente en la primera ejecución
-   Todos los ViewModels usan `ObservableObject` de CommunityToolkit.Mvvm
-   Los comandos se definen con `[RelayCommand]` attribute
-   Las propiedades observables usan `[ObservableProperty]` attribute
-   La navegación usa parámetros tipados con `IQueryAttributable`
