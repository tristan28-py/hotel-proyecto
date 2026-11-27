# Diagrama de Arquitectura y Capas

La solución sigue Arquitectura Limpia en 5 capas principales, apoyada por `Hotel.Utilitario` para clases transversales y `Hotel.Tests` para pruebas automatizadas. La regla central que se respeta en las referencias de proyecto (`.csproj`) es que las dependencias apuntan hacia `Hotel.Dominio`, y la interfaz de escritorio (`Hotel.WindowsForms`) nunca accede de forma directa a SQL Server ni a Entity Framework Core.

## Diagrama de Capas y Flujo de Comunicación

```mermaid
flowchart TD
    subgraph UI["Capa 5: Presentación (Hotel.WindowsForms)"]
        Vistas["13 Formularios WinForms + PanelAsistenteSoporte"]
        CtrlUI["Controladores MVC (HotelControllers)"]
        HttpCli["HotelApiClient (HttpClient + JWT)"]
        RtCli["HotelRealtimeService (SignalR Client)"]
        Bot["AsistenteSoporteService (local por roles)"]
    end

    subgraph API["Capa 4: API REST y Tiempo Real (Hotel.Api)"]
        Controllers["Controladores REST (Auth, Habitaciones, Clientes, Reservaciones, Pagos, Restaurante, Reportes, Health)"]
        Hub["HotelHub (SignalR: grupos staff, catalogo, cliente:id)"]
        Jwt["JwtTokenService + Validación de estado activo"]
    end

    subgraph BLL["Capa 2: Lógica de Negocio (Hotel.LogicaNegocio)"]
        ServiciosLN["Servicios LN (HabitacionLN, ReservacionLN, PagoLN, RestauranteLN, ReporteLN, ClienteLN, AuthLN)"]
        Mapper["AutoMapperProfile + ValidadorNegocio"]
    end

    subgraph DAL["Capa 3: Acceso a Datos (Hotel.AccesoDatos)"]
        UoW["UnidadTrabajoEF (Transacciones SQL)"]
        Repo["RepositorioAD<T> (EF Core + IQueryable)"]
        Ctx["HotelContext (Database-First)"]
    end

    subgraph DOM["Capa 1: Dominio (Hotel.Dominio - 0 NuGets externos)"]
        Ent["Entidades y DTOs tipados"]
        Reglas["CalculadoraTarifas + RangoFechas + Enums"]
        Ifaces["Interfaces IRepositorioAD, IUnidadTrabajoEF e I*LN"]
    end

    DB[("SQL Server: hotel_db")]

    Vistas --> CtrlUI
    Vistas --> Bot
    CtrlUI --> HttpCli
    Vistas --> RtCli
    HttpCli -- "HTTPS / JSON + Bearer JWT" --> Controllers
    RtCli -- "WebSockets / SignalR" --> Hub

    Controllers --> Ifaces
    Controllers --> Jwt
    ServiciosLN -. implementa .-> Ifaces
    ServiciosLN --> Mapper
    ServiciosLN --> Reglas
    UoW -. implementa .-> Ifaces
    UoW --> Repo
    Repo --> Ctx
    Ctx --> DB
```

## Responsabilidad de cada proyecto

1. **Hotel.Dominio**
   - No instala paquetes NuGet externos.
   - Contiene las entidades mapeadas a `hotel_db`, los DTOs (`ET*` y modelos de solicitud/respuesta), las enumeraciones de estado, los contratos de repositorio y lógica de negocio, y reglas puras como `RangoFechas` y `CalculadoraTarifas`.
2. **Hotel.LogicaNegocio**
   - Implementa los casos de uso del hotel: validación de fechas y traslapes, cálculo de tarifas en colones, transacciones de reserva/check-in/check-out, pagos parciales, comandas de restaurante, reportes y autenticación.
   - Depende únicamente de `Hotel.Dominio` y `Hotel.Utilitario`, recibiendo `IUnidadTrabajoEF` por inyección de dependencias.
3. **Hotel.AccesoDatos**
   - Implementa `IUnidadTrabajoEF` y `IRepositorioAD<T>` sobre Entity Framework Core y SQL Server (`HotelContext`).
   - Encapsula el manejo de transacciones (`Serializable` para operaciones críticas), `RowVersion` y traducción de errores SQL (llaves duplicadas, violación de FK, deadlocks).
4. **Hotel.Api**
   - Expone los endpoints REST, configura la inyección de dependencias, autenticación JWT Bearer, autorización por roles y notificaciones SignalR mediante `HotelHub`.
   - Es el único proyecto que lee la cadena de conexión desde `appsettings.json` / `appsettings.Development.json`.
5. **Hotel.WindowsForms**
   - Referencia únicamente a `Hotel.Utilitario`. No tiene referencias a `Hotel.Dominio`, `Hotel.AccesoDatos`, `Hotel.LogicaNegocio`, EF Core ni `SqlClient`.
   - Organiza la vista en formularios, controladores MVC livianos, modelos propios (`HotelClientModels`), exportador de reportes (`ClosedXML` y `QuestPDF`) y el asistente de soporte local por roles.
6. **Hotel.Utilitario y Hotel.Tests**
   - `Hotel.Utilitario` provee `Result<T>` (estandariza respuestas exitosas y códigos HTTP de error) y `SeguridadHelper` (hashing PBKDF2-SHA256).
   - `Hotel.Tests` valida reglas de negocio, consultas EF Core, seguridad de la API, exportación de reportes, aislamiento del chatbot y comportamiento de formularios WinForms.
