# Backend Hardening Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Harden the 5-layer Clean Architecture backend, SQL Server schema, JWT security, SignalR real-time routing, reports, and minimal WinForms HTTP auth bridge of `HotelProyecto` with an automated xUnit test suite (`Hotel.Tests`) verifying every defensive edge case.

**Architecture:** Enforce strict Clean Architecture by removing external NuGets from `Hotel.Dominio` (moving `AutoMapperProfile` into `Hotel.LogicaNegocio`), adding `IRelojHotel`/`OpcionesHotel` for deterministic hotel-timezone rules, fail-closed `IQueryable` and `Serializable` transactional integrity in `Hotel.LogicaNegocio`/`Hotel.AccesoDatos`, JWT Bearer authentication with immediate active-account validation and guest ownership isolation in `Hotel.Api`, group-scoped SignalR notifications plus a 100-event in-memory activity buffer for the future support chatbot, and SQL Server `CHECK`/index reinforcement.

**Architecture Diagram:**

```mermaid
graph TD
    subgraph "Presentation (WinForms MVC)"
        WF[Hotel.WindowsForms<br/>HotelApiClient + SignalR JWT]
    end
    subgraph "API & Security (Composition Root)"
        API[Hotel.Api Controllers<br/>JWT + Roles + Ownership]
        HUB[HotelHub SignalR<br/>Groups: staff / catalogo / cliente:id]
        ACT[RegistroActividadOperativa<br/>100-event buffer]
    end
    subgraph "Application (Zero EF Core)"
        LN[Hotel.LogicaNegocio<br/>8 LN Services + AutoMapperProfile + RelojHotel]
    end
    subgraph "Domain (Zero External NuGets)"
        DOM[Hotel.Dominio<br/>Entities + DTOs + Interfaces + ReglasNegocio]
        UTIL[Hotel.Utilitario<br/>Result + SeguridadHelper PBKDF2]
    end
    subgraph "Infrastructure"
        AD[Hotel.AccesoDatos<br/>HotelContext + RepositorioAD + UnidadTrabajoEF]
        SQL[(SQL Server hotel_db<br/>CHECK + Filtered UNIQUE + Indexes)]
    end
    subgraph "Verification"
        TESTS[Hotel.Tests xUnit<br/>SQLite InMemory + WebApplicationFactory]
    end

    WF -->|HTTPS/REST + Bearer JWT| API
    WF -->|SignalR + access_token| HUB
    API --> LN
    API --> HUB
    HUB --> ACT
    LN --> DOM
    AD --> DOM
    API --> AD
    DOM --> UTIL
    WF --> UTIL
    AD --> SQL
    TESTS -.-> API
    TESTS -.-> LN
    TESTS -.-> DOM
```

**Tech Stack:** C# / .NET 10 (`net10.0`, `net10.0-windows`), Entity Framework Core `10.0.15`, SQL Server Express (`hotel_db`), AutoMapper `16.3.0`, ASP.NET Core Web API + `Microsoft.AspNetCore.Authentication.JwtBearer` `10.0.15`, SignalR, Swashbuckle `10.3.1`, xUnit + `Microsoft.EntityFrameworkCore.Sqlite` `10.0.15` + `Microsoft.AspNetCore.Mvc.Testing` `10.0.15`.

**Spec:** [2026-11-25-backend-hardening-design.md](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/docs/superpowers/specs/2026-11-25-backend-hardening-design.md)

## Global Constraints

- **Clean Architecture boundaries:** `Hotel.Utilitario` (0 refs, 0 NuGets); `Hotel.Dominio` (only `Hotel.Utilitario`, **0 external NuGets**); `Hotel.LogicaNegocio` (only `Hotel.Dominio` + `AutoMapper`, **0 EF Core / `AccesoDatos` refs**); `Hotel.AccesoDatos` (only `Hotel.Dominio` + EF Core); `Hotel.WindowsForms` (only `Hotel.Utilitario`, **0 DB/SQL/internal layer refs**).
- **Zero raw SQL in C#:** 100% EF Core LINQ (`IQueryable`); zero `FromSqlRaw`/`ExecuteSqlRaw`/`SqlConnection`; connection strings external only (`appsettings*.json` / env vars).
- **Fail-closed & atomic transactions:** Every `Result<T>` from `ContarAsync`, `EjecutarConsultaAsync`, `InsertarAsync`, `ModificarAsync`, `EliminarAsync` inside LN methods must check `!res.Success` and immediately `RollbackAsync()` inside transactions before returning failure.
- **Backwards-compatible JSON & routes:** Existing DTO property names and HTTP endpoints remain intact; new DTO fields and query parameters are strictly additive/optional.
- **Preserve uncommitted work:** Never `git add -A`, `git reset`, or touch the user's unrelated uncommitted WinForms/assets files; stage only the exact files belonging to each task.
- **PowerShell 5.1 shell:** Commands run in Windows PowerShell 5.1 (chain dependent steps with `; if ($LASTEXITCODE -eq 0) { ... }`, not `&&`).
- **Build & warnings floor:** `dotnet build Hotel.sln` must finish with `0 Errors, 0 Warnings`; `dotnet test Hotel.Tests` must pass 100%.

## Review Focus

1. **Whitespace, accent normalization & SQL max-length boundaries:** `"  101  "`, `"Cédula"` (with accent), and `Observaciones` + cancel `motivo` exceeding 500 chars must normalize/validate cleanly instead of causing SQL truncation or `CK_Clientes_TipoDocumento` errors (pinned in Tasks 3 & 4).
2. **Stale client `RowVersion` & transaction rollback atomicity:** Concurrent edits/check-outs with an obsolete `RowVersion` must return `409 Conflict` and leave zero partial payments or status mutations in DB (pinned in Tasks 2, 4 & 8).
3. **Hotel local timezone vs UTC midnight boundary:** Payments or orders recorded late evening hotel time (after 00:00 UTC) must fall inside the correct hotel business date in reports and stay-date checks (pinned in Tasks 5 & 6).
4. **Sub-cent rounding & extreme financial bounds:** `Monto = 0.001m` (rounds to `0.00m`), negative `MontoPagoFinal`, or negative `AjustesCheckOut` causing `TotalGeneral < 0` must fail with `400 Bad Request` before hitting SQL `CHECK` constraints (pinned in Tasks 4 & 5).
5. **Non-`Result<T>` HTTP 400 errors & repeated `FrmLogin` retries:** `HotelApiClient.ActualizarBaseUrl` called across multiple login attempts must never throw `InvalidOperationException`, and ASP.NET Core `ModelState` 400 payloads must never deserialize as `Success == true` (pinned in Tasks 1, 8 & 9).

---

## File Structure Map

- **Utilities & Domain (`Hotel.Utilitario`, `Hotel.Dominio`):**
  - Modify: `Hotel.Utilitario/Result.cs`, `Hotel.Utilitario/SeguridadHelper.cs`
  - Modify: `Hotel.Dominio/Hotel.Dominio.csproj`, `Hotel.Dominio/ReglasNegocio/CalculadoraTarifas.cs`, `Hotel.Dominio/EntidadesTipadas/EntidadesTipadas.cs`, `Hotel.Dominio/EntidadesTipadas/HotelDTOs.cs`, `Hotel.Dominio/InterfazAD/IRepositorioAD.cs`, `Hotel.Dominio/InterfazAD/IUnidadTrabajoEF.cs`, `Hotel.Dominio/InterfazLN/InterfacesLN.cs`
  - Delete: `Hotel.Dominio/DTO/AutoMapperProfile.cs` (moved to `Hotel.LogicaNegocio/Mappers/AutoMapperProfile.cs`)
  - Create: `Hotel.Dominio/ReglasNegocio/IRelojHotel.cs`, `Hotel.Dominio/ReglasNegocio/OpcionesHotel.cs`
- **Data Access & Database (`Hotel.AccesoDatos`, `Database`):**
  - Modify: `Hotel.AccesoDatos/Hotel.AccesoDatos.csproj`, `Hotel.AccesoDatos/Implementaciones/RepositorioAD.cs`, `Hotel.AccesoDatos/Implementaciones/UnidadTrabajoEF.cs`, `Database/02_hotel_db_tablas_y_datos.sql`
  - Create: `Database/03_migracion_integridad_y_indices.sql`
- **Application / Business Logic (`Hotel.LogicaNegocio`):**
  - Modify: `Hotel.LogicaNegocio/Hotel.LogicaNegocio.csproj`, all 8 files under `Hotel.LogicaNegocio/Implementaciones/`
  - Create: `Hotel.LogicaNegocio/Mappers/AutoMapperProfile.cs`, `Hotel.LogicaNegocio/Servicios/RelojHotel.cs`, `Hotel.LogicaNegocio/Servicios/ValidadorNegocio.cs`
- **API, Auth & SignalR (`Hotel.Api`):**
  - Modify: `Hotel.Api/Hotel.Api.csproj`, `Hotel.Api/appsettings.json`, `Hotel.Api/appsettings.Development.json`, `Hotel.Api/Program.cs`, `Hotel.Api/Hubs/HotelHub.cs`, all 10 controllers in `Hotel.Api/Controllers/`
  - Create: `Hotel.Api/Servicios/JwtTokenService.cs`, `Hotel.Api/Servicios/RegistroActividadOperativa.cs`
- **Minimal WinForms Auth Bridge (`Hotel.WindowsForms`):**
  - Modify: `Hotel.WindowsForms/Models/HotelClientModels.cs`, `Hotel.WindowsForms/Services/HotelApiClient.cs`, `Hotel.WindowsForms/Services/HotelRealtimeService.cs`, `Hotel.WindowsForms/Controllers/HotelControllers.cs`, `Hotel.WindowsForms/Views/FrmLogin.cs`, `Hotel.WindowsForms/Views/FrmPrincipal.cs`
- **Test Suite (`Hotel.Tests`):**
  - Modify: `Hotel.sln`
  - Create: `Hotel.Tests/Hotel.Tests.csproj`, `Hotel.Tests/Infraestructura/SqliteHotelContext.cs`, `Hotel.Tests/Infraestructura/RelojFalso.cs`, `Hotel.Tests/Infraestructura/HotelTestFixture.cs`, `Hotel.Tests/Infraestructura/HotelApiFactory.cs`, `Hotel.Tests/DominioYUtilidadesTests.cs`, `Hotel.Tests/AccesoDatosTests.cs`, `Hotel.Tests/CatalogosYClientesLNTests.cs`, `Hotel.Tests/ReservacionLNTests.cs`, `Hotel.Tests/PagosYRestauranteLNTests.cs`, `Hotel.Tests/ReportesYSignalRTests.cs`, `Hotel.Tests/ApiSeguridadIntegrationTests.cs`

---

### Task 1: Domain Purity, Core Utilities (`Result<T>`, PBKDF2, `IRelojHotel`, `CalculadoraTarifas`) & `Hotel.Tests` Bootstrap

**Files:**
- Modify: [Result.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.Utilitario/Result.cs), [SeguridadHelper.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.Utilitario/SeguridadHelper.cs), [Hotel.Dominio.csproj](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.Dominio/Hotel.Dominio.csproj), [CalculadoraTarifas.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.Dominio/ReglasNegocio/CalculadoraTarifas.cs), [Hotel.LogicaNegocio.csproj](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.LogicaNegocio/Hotel.LogicaNegocio.csproj), [Program.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.Api/Program.cs), [Hotel.sln](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.sln)
- Delete: [AutoMapperProfile.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.Dominio/DTO/AutoMapperProfile.cs)
- Create: `Hotel.Dominio/ReglasNegocio/IRelojHotel.cs`, `Hotel.Dominio/ReglasNegocio/OpcionesHotel.cs`, `Hotel.LogicaNegocio/Mappers/AutoMapperProfile.cs`, `Hotel.LogicaNegocio/Servicios/RelojHotel.cs`, `Hotel.Tests/Hotel.Tests.csproj`, `Hotel.Tests/Infraestructura/RelojFalso.cs`, `Hotel.Tests/DominioYUtilidadesTests.cs`

**Interfaces:**
- Consumes: Existing `Hotel.Dominio.Entidades.*`, `Hotel.Dominio.EntidadesTipadas.*`, `Hotel.Dominio.ReglasNegocio.RangoFechas`.
- Produces:
  - `Result<T>()` default: `Success = false; Error = string.Empty; StatusCode = 500;`
  - `SeguridadHelper.HashPassword(string password)` → `"PBKDF2$100000$<saltB64>$<hashB64>"`
  - `SeguridadHelper.VerifyPassword(string password, string storedHash, out bool needsRehash)` → `bool`
  - `Hotel.Dominio.ReglasNegocio.IRelojHotel`: `DateTime UtcNow`, `DateTime LocalNow`, `DateOnly HoyHotel`, `(DateTime InicioUtc, DateTime FinExclusivoUtc) RangoLocalAUtc(DateOnly desde, DateOnly hasta)`, `DateTime ConvertirLocalAUtc(DateTime fechaHora)`, `DateOnly ConvertirUtcAFechaHotel(DateTime fechaUtc)`, `TimeOnly ConvertirUtcAHoraHotel(DateTime fechaUtc)`
  - `Hotel.Dominio.ReglasNegocio.OpcionesHotel`: `TimeZoneId` (`"Central America Standard Time"`), `PorcentajeIva` (`0.16m`), `HoraAperturaRestaurante` (`new TimeOnly(6, 0)`), `HoraCierreRestaurante` (`new TimeOnly(23, 0)`), `MinutosLimiteModificacionPedido` (`15`)
  - `Hotel.LogicaNegocio.Mappers.AutoMapperProfile` (exact maps moved from `Hotel.Dominio.DTO`)
  - `Hotel.LogicaNegocio.Servicios.RelojHotel : IRelojHotel`
  - `Hotel.Tests.Infraestructura.RelojFalso : IRelojHotel`

- [ ] **Step 1: Scaffold `Hotel.Tests` xUnit project, register in `Hotel.sln`, and write failing tests in `Hotel.Tests/DominioYUtilidadesTests.cs`**

Create `Hotel.Tests/Hotel.Tests.csproj` (`net10.0`, packages: `xunit` `2.9.3`, `xunit.runner.visualstudio` `3.0.2`, `Microsoft.NET.Test.Sdk` `17.13.0`, `Microsoft.EntityFrameworkCore.Sqlite` `10.0.15`, `Microsoft.AspNetCore.Mvc.Testing` `10.0.15`; project references to `Hotel.Utilitario`, `Hotel.Dominio`, `Hotel.AccesoDatos`, `Hotel.LogicaNegocio`, `Hotel.Api`) and add it to `Hotel.sln` via `dotnet sln Hotel.sln add Hotel.Tests/Hotel.Tests.csproj`.

Write `Hotel.Tests/DominioYUtilidadesTests.cs` asserting:
```csharp
[Fact]
public void Result_DefaultConstructor_YDeserializacionProblemDetails_RetornaSuccessFalse()
{
    var r = new Result<string>();
    Assert.False(r.Success);
    Assert.Equal(500, r.StatusCode);

    var problem = System.Text.Json.JsonSerializer.Deserialize<Result<string>>(
        "{\"title\":\"One or more validation errors occurred.\",\"status\":400}",
        new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    Assert.NotNull(problem);
    Assert.False(problem!.Success);
}

[Fact]
public void SeguridadHelper_HashYVerify_UsaPbkdf2YDetectaLegacySha256()
{
    string pbkdf2 = SeguridadHelper.HashPassword("ClaveSegura2026!");
    Assert.StartsWith("PBKDF2$100000$", pbkdf2);
    Assert.True(SeguridadHelper.VerifyPassword("ClaveSegura2026!", pbkdf2, out bool rehash1));
    Assert.False(rehash1);
    Assert.False(SeguridadHelper.VerifyPassword("OtraClave", pbkdf2, out _));

    // Legacy seed hash for "admin123" from 02_hotel_db_tablas_y_datos.sql
    const string legacyAdminHash = "573A9E4FF687BC0104427E921407309A2DBE2FF5563A360056F0B8D45CBCE3C1";
    Assert.True(SeguridadHelper.VerifyPassword("admin123", legacyAdminHash, out bool rehashLegacy));
    Assert.True(rehashLegacy);
}

[Fact]
public void RangoFechas_BackToBackNoTraslapa_TraslapeParcialSi()
{
    Assert.False(RangoFechas.HayTraslape(new(2026, 6, 12), new(2026, 6, 15), new(2026, 6, 10), new(2026, 6, 12)));
    Assert.True(RangoFechas.HayTraslape(new(2026, 6, 11), new(2026, 6, 15), new(2026, 6, 10), new(2026, 6, 12)));
    Assert.Throws<ArgumentException>(() => new RangoFechas(new(2026, 6, 12), new(2026, 6, 12)));
}

[Fact]
public void CalculadoraTarifas_CalculaSemanaSantaDinamica_VeranoAgosto_EIva21()
{
    // 2027 Easter Sunday is March 28 -> March 25 (Thu) is Semana Santa (+25%)
    var semanaSanta2027 = CalculadoraTarifas.Calcular(new(2027, 3, 25), new(2027, 3, 26), 100m, 2, 2, false, 0.21m);
    Assert.Equal(25m, semanaSanta2027.RecargoTemporada);
    Assert.Equal(0.21m, semanaSanta2027.PorcentajeIva);
    Assert.Equal(26.25m, semanaSanta2027.Impuestos);

    // August 10, 2026 (Mon) is Summer high season (+25%)
    var veranoAgosto = CalculadoraTarifas.Calcular(new(2026, 8, 10), new(2026, 8, 11), 100m, 2, 2, false, 0.16m);
    Assert.Equal(25m, veranoAgosto.RecargoTemporada);
}

[Fact]
public void HotelDominio_NoReferenciaAutoMapper()
{
    var refs = typeof(RangoFechas).Assembly.GetReferencedAssemblies();
    Assert.DoesNotContain(refs, a => a.Name == "AutoMapper");
}
```

- [ ] **Step 2: Run tests to verify they fail**

Run: `dotnet test Hotel.Tests --filter DominioYUtilidadesTests`
Expected: FAIL (compile error on `VerifyPassword` / failing assertions on `Result`, `CalculadoraTarifas`, `AutoMapper` reference).

- [ ] **Step 3: Implement `Result<T>`, `SeguridadHelper` PBKDF2, `IRelojHotel`, `OpcionesHotel`, `RelojHotel`, `CalculadoraTarifas` Computus Easter & Summer, and move `AutoMapperProfile`**

1. Update `Hotel.Utilitario/Result.cs`: parameterless constructor sets `Success = false; Error = string.Empty; StatusCode = 500;`.
2. Update `Hotel.Utilitario/SeguridadHelper.cs`: implement PBKDF2-SHA256 (`100_000` iterations, 16-byte `RandomNumberGenerator.GetBytes(16)`, 32-byte derived key, `CryptographicOperations.FixedTimeEquals`) plus legacy SHA-256 hex verification setting `needsRehash = true`.
3. Create `Hotel.Dominio/ReglasNegocio/IRelojHotel.cs` and `Hotel.Dominio/ReglasNegocio/OpcionesHotel.cs` with the exact members in **Interfaces** above.
4. Update `Hotel.Dominio/ReglasNegocio/CalculadoraTarifas.cs`:
   - Add private helper `ObtenerDomingoPascua(int anio)` (Anonymous Gregorian Computus algorithm) so `esTemporadaAlta` covers: Semana Santa (`dia >= pascua.AddDays(-7) && dia <= pascua`), Verano (`dia.Month is 7 or 8`), and Navidad/Año Nuevo (`(dia.Month == 12 && dia.Day >= 15) || (dia.Month == 1 && dia.Day <= 10)`).
   - Guard `porcentajeIva` in `0.00m..0.30m` (throwing `ArgumentOutOfRangeException` otherwise).
5. Move `Hotel.Dominio/DTO/AutoMapperProfile.cs` → `Hotel.LogicaNegocio/Mappers/AutoMapperProfile.cs` (namespace `Hotel.LogicaNegocio.Mappers`), delete `Hotel.Dominio/DTO/AutoMapperProfile.cs`, remove `<PackageReference Include="AutoMapper" />` from `Hotel.Dominio/Hotel.Dominio.csproj`, add `<PackageReference Include="AutoMapper" Version="16.3.0" />` to `Hotel.LogicaNegocio/Hotel.LogicaNegocio.csproj`, and update `using Hotel.LogicaNegocio.Mappers;` in `Hotel.Api/Program.cs` (registering `OpcionesHotel` and `IRelojHotel`/`RelojHotel` too).
6. Create `Hotel.LogicaNegocio/Servicios/RelojHotel.cs` and `Hotel.Tests/Infraestructura/RelojFalso.cs` (supporting fixed `UtcNow` + Costa Rica UTC-6 fixed `TimeZoneInfo.CreateCustomTimeZone`).

- [ ] **Step 4: Verify tests and full build pass**

Run: `dotnet test Hotel.Tests --filter DominioYUtilidadesTests; if ($LASTEXITCODE -eq 0) { dotnet build Hotel.sln -v minimal }`
Expected: All `DominioYUtilidadesTests` PASS; `Hotel.sln` compiles with 0 errors and 0 warnings.

- [ ] **Step 5: Commit Task 1**

Run:
```powershell
git add Hotel.sln Hotel.Utilitario/Result.cs Hotel.Utilitario/SeguridadHelper.cs Hotel.Dominio/Hotel.Dominio.csproj Hotel.Dominio/DTO/AutoMapperProfile.cs Hotel.Dominio/ReglasNegocio/CalculadoraTarifas.cs Hotel.Dominio/ReglasNegocio/IRelojHotel.cs Hotel.Dominio/ReglasNegocio/OpcionesHotel.cs Hotel.LogicaNegocio/Hotel.LogicaNegocio.csproj Hotel.LogicaNegocio/Mappers/AutoMapperProfile.cs Hotel.LogicaNegocio/Servicios/RelojHotel.cs Hotel.Api/Program.cs Hotel.Tests/Hotel.Tests.csproj Hotel.Tests/Infraestructura/RelojFalso.cs Hotel.Tests/DominioYUtilidadesTests.cs
if ($LASTEXITCODE -eq 0) { git commit -m "feat(domain): remove AutoMapper from Dominio, add PBKDF2, IRelojHotel, Computus pricing and Hotel.Tests" }
```

---

### Task 2: Data Access Hardening (`IUnidadTrabajoEF`, `RepositorioAD`, SQL Constraints & Idempotent Migration)

**Files:**
- Modify: [IRepositorioAD.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.Dominio/InterfazAD/IRepositorioAD.cs), [IUnidadTrabajoEF.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.Dominio/InterfazAD/IUnidadTrabajoEF.cs), [RepositorioAD.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.AccesoDatos/Implementaciones/RepositorioAD.cs), [UnidadTrabajoEF.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.AccesoDatos/Implementaciones/UnidadTrabajoEF.cs), [Hotel.AccesoDatos.csproj](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.AccesoDatos/Hotel.AccesoDatos.csproj), [02_hotel_db_tablas_y_datos.sql](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Database/02_hotel_db_tablas_y_datos.sql)
- Create: `Database/03_migracion_integridad_y_indices.sql`, `Hotel.Tests/Infraestructura/SqliteHotelContext.cs`, `Hotel.Tests/Infraestructura/HotelTestFixture.cs`, `Hotel.Tests/AccesoDatosTests.cs`

**Interfaces:**
- Consumes: Task 1 (`Result<T>`, `AutoMapperProfile`, `RelojFalso`).
- Produces:
  - `IRepositorioAD<TEntity>.AplicarRowVersionOriginal(TEntity objEntidad, byte[] rowVersion)`
  - `IUnidadTrabajoEF.PuedeConectarAsync()` → `Task<bool>`
  - `Hotel.Tests.Infraestructura.SqliteHotelContext : HotelContext` (adapts `sysutcdatetime()` → `CURRENT_TIMESTAMP` and adds SQLite `RowVersion` default + `AFTER UPDATE` trigger on `Reservaciones` so `DbUpdateConcurrencyException` fires identically to SQL Server)
  - `Hotel.Tests.Infraestructura.HotelTestFixture` (creates isolated in-memory SQLite DB with seed helper, `UnidadTrabajoEF`, `IMapper`, `RelojFalso`, `OpcionesHotel`)

- [ ] **Step 1: Create `SqliteHotelContext`, `HotelTestFixture` and write failing `Hotel.Tests/AccesoDatosTests.cs`**

Create `Hotel.Tests/Infraestructura/SqliteHotelContext.cs` (inheriting `HotelContext`, overriding `OnModelCreating` after `base.OnModelCreating(modelBuilder)` to switch `sysutcdatetime()` defaults to `CURRENT_TIMESTAMP` and give `Reservacione.RowVersion` a default blob) plus trigger creation SQL inside `HotelTestFixture.EnsureCreatedAsync()`:
```sql
CREATE TRIGGER IF NOT EXISTS TR_Reservaciones_RowVersion_Update
AFTER UPDATE ON Reservaciones
BEGIN
    UPDATE Reservaciones SET RowVersion = randomblob(8) WHERE Id = NEW.Id;
END;
```
Write `Hotel.Tests/AccesoDatosTests.cs` asserting:
- `DiscardChanges_NoLanzaInvalidOperationException_AlDescartarEntidadAgregadaYModificada()`
- `AplicarRowVersionOriginal_ConTokenObsoleto_Retorna409ConMensajeAmigable()`
- `InsertarDuplicado_SanitizaErrorSqlYNoFiltraDetallesInternos()` (asserts `StatusCode == 409` or `400`, `!Error.Contains("UNIQUE constraint failed")` and `!Error.Contains("UQ_")`)
- `PuedeConectarAsync_RetornaTrueConConexionActiva()`

- [ ] **Step 2: Run tests to verify they fail**

Run: `dotnet test Hotel.Tests --filter AccesoDatosTests`
Expected: FAIL (compile error for missing `AplicarRowVersionOriginal` / `PuedeConectarAsync`).

- [ ] **Step 3: Implement `IRepositorioAD`, `IUnidadTrabajoEF`, `RepositorioAD` error sanitization, `UnidadTrabajoEF` fixes, and SQL scripts**

1. Add `void AplicarRowVersionOriginal(TEntity objEntidad, byte[] rowVersion);` to `IRepositorioAD<TEntity>` and implement in `RepositorioAD<TEntity>` setting `_context.Entry(objEntidad).Property("RowVersion").OriginalValue = rowVersion;`.
2. Add `Task<bool> PuedeConectarAsync();` to `IUnidadTrabajoEF` and implement in `UnidadTrabajoEF` calling `_contexto.Database.CanConnectAsync()`. Fix `DiscardChanges()` iterating `_contexto.ChangeTracker.Entries().ToList()`.
3. In `RepositorioAD<TEntity>`: add private `TraducirErrorDb(DbUpdateException ex)` inspecting `Microsoft.Data.SqlClient.SqlException` (`Number` `2601`/`2627` → `(409, "Ya existe un registro con los mismos datos únicos.")`, `547` → `(409, "La operación viola una restricción de integridad o relación de datos.")`, `1205` → `(409, "Conflicto temporal de concurrencia en la base de datos. Intente nuevamente.")`, `2628`/`8152` → `(400, "Uno de los campos excede la longitud máxima permitida.")`) and SQLite/generic fallback (`UNIQUE` → `409`, `FOREIGN KEY`/`CHECK` → `409`/`400`), never leaking `ex.InnerException?.Message` to callers; catch `Exception` returns generic 500 message (`"Error interno de persistencia."`).
4. Check `System.Security.Cryptography.Pkcs` in `Hotel.AccesoDatos.csproj`: test removing it + running `dotnet list Hotel.sln package --vulnerable --include-transitive`; keep removed only if 0 vulnerable packages remain.
5. Update `Database/02_hotel_db_tablas_y_datos.sql` with all new `CHECK` constraints (`Reservaciones` non-negative amounts & check-out requires check-in; `PedidosRestaurante` non-negative subtotal/recargo & mesa required when `EsRoomService = 0`; `Usuarios` `Rol <> N'Cliente' OR ClienteId IS NOT NULL`), filtered `UNIQUE` `UX_Pagos_NumeroComprobante`, 8 nonclustered indexes, seed Habitación `304` = `Disponible`, and seed `RES-2026-0003` starting `@Hoy` (`DATEADD(DAY, 3, @Hoy)`).
6. Create idempotent `Database/03_migracion_integridad_y_indices.sql` (`IF NOT EXISTS` guards for every constraint and index, plus safe cleanup of Room 304 and `RES-2026-0003` only if still in seed state) and execute it on `localhost\SQLEXPRESS` `hotel_db` via `sqlcmd`.

- [ ] **Step 4: Apply SQL migration locally and verify tests + build**

Run:
```powershell
sqlcmd -S "localhost\SQLEXPRESS" -d hotel_db -U sa -P 123 -C -i Database\03_migracion_integridad_y_indices.sql
if ($LASTEXITCODE -eq 0) { dotnet test Hotel.Tests --filter AccesoDatosTests }
```
Expected: `sqlcmd` exits 0; all `AccesoDatosTests` PASS.

- [ ] **Step 5: Commit Task 2**

Run:
```powershell
git add Hotel.Dominio/InterfazAD/IRepositorioAD.cs Hotel.Dominio/InterfazAD/IUnidadTrabajoEF.cs Hotel.AccesoDatos/Hotel.AccesoDatos.csproj Hotel.AccesoDatos/Implementaciones/RepositorioAD.cs Hotel.AccesoDatos/Implementaciones/UnidadTrabajoEF.cs Database/02_hotel_db_tablas_y_datos.sql Database/03_migracion_integridad_y_indices.sql Hotel.Tests/Infraestructura/SqliteHotelContext.cs Hotel.Tests/Infraestructura/HotelTestFixture.cs Hotel.Tests/AccesoDatosTests.cs
if ($LASTEXITCODE -eq 0) { git commit -m "feat(data): harden RepositorioAD/UnidadTrabajoEF concurrency, error sanitization and SQL integrity constraints" }
```

---

### Task 3: Catalog & Guest Hardening (`TipoHabitacionLN`, `HabitacionLN`, `ClienteLN`)

**Files:**
- Create: `Hotel.LogicaNegocio/Servicios/ValidadorNegocio.cs`, `Hotel.Tests/CatalogosYClientesLNTests.cs`
- Modify: [InterfacesLN.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.Dominio/InterfazLN/InterfacesLN.cs), [TipoHabitacionLN.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.LogicaNegocio/Implementaciones/TipoHabitacionLN.cs), [HabitacionLN.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.LogicaNegocio/Implementaciones/HabitacionLN.cs), [ClienteLN.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.LogicaNegocio/Implementaciones/ClienteLN.cs)

**Interfaces:**
- Consumes: Task 1 (`IRelojHotel`), Task 2 (`HotelTestFixture`).
- Produces:
  - `Hotel.LogicaNegocio.Servicios.ValidadorNegocio`: `NormalizarTipoDocumento(string? valor)`, `EsEmailValido(string? email)`, `ValidarLongitud(string? valor, int max, string campo)`, `AnexarObservacionSegura(string? actual, string anexo, int max = 500)`
  - `IHabitacionLN.ListarAsync(bool soloActivas = false, int? tipoHabitacionId = null, string? estado = null, int? capacidadMinima = null, decimal? tarifaMin = null, decimal? tarifaMax = null, string? ordenarPor = null)`
  - `IHabitacionLN.BuscarDisponiblesAsync(DateOnly fechaInicio, DateOnly fechaFin, int cantidadHuespedes, int? tipoHabitacionId = null, decimal? tarifaMin = null, decimal? tarifaMax = null)`

- [ ] **Step 1: Write failing `Hotel.Tests/CatalogosYClientesLNTests.cs`**

Assert every defensive & Review Focus scenario:
- `TipoHabitacion_ReducirCapacidadPorDebajoDeReservaActiva_Retorna409()`
- `TipoHabitacion_EliminarConHabitacionInactivaAsociada_Retorna409()`
- `Habitacion_InsertarConEstadoOcupadaOReservada_Retorna400_YValidaRetorna201()`
- `Habitacion_CambiarTipoMenorCapacidadConReservaActiva_Retorna409()`
- `Habitacion_CambiarEstadoManualAOcupada_Retorna400_YEnCursoBloqueaCambio409()`
- `Habitacion_PasarAMantenimientoConReservaConfirmadaHoy_Retorna409()`
- `Habitacion_DesactivarConReservaPendientePago_Retorna409()`
- `Habitacion_ListarConFiltrosTarifaYOrdenamiento_YBuscarDisponiblesRechazaFechaPasada()`
- `Cliente_NormalizaCedulaConTilde_TrimCampos_ValidaLongitudesYEdadAdulta()`
- `Cliente_HistorialIncluyeAjustesCheckOutYSaldoPendienteReal()`

- [ ] **Step 2: Run tests to verify they fail**

Run: `dotnet test Hotel.Tests --filter CatalogosYClientesLNTests`
Expected: FAIL.

- [ ] **Step 3: Implement `ValidadorNegocio`, `TipoHabitacionLN`, `HabitacionLN`, and `ClienteLN`**

1. Create `Hotel.LogicaNegocio/Servicios/ValidadorNegocio.cs` with exact helpers in **Interfaces** (`"Cédula"`/`"cedula"` → `"Cedula"`, `"dni"` → `"DNI"`, `"pasaporte"` → `"Pasaporte"`).
2. Update `IHabitacionLN` in `Hotel.Dominio/InterfazLN/InterfacesLN.cs` with the additive optional filter parameters.
3. Harden `TipoHabitacionLN`: lengths (`Nombre <= 80`, `Descripcion <= 300`), bounds (`CapacidadAdultos 1..20`, `CapacidadNinos 0..20`, `PrecioBasePorNoche > 0 && <= 100_000m` rounded 2 decimals), fail-closed duplicate/children checks, and capacity-reduction check against `PendientePago`/`Confirmada`/`EnCurso` reservations (`409`).
4. Harden `HabitacionLN` (inject `IRelojHotel`): lengths (`Numero <= 10`, `AmenidadesAdicionales <= 250`), `Piso 1..100`, block initial `Ocupada`/`Reservada`, return `201 Created` on insert, validate type-change capacity against active reservations (`409`), block `CambiarEstadoOperativoAsync` on inactive rooms (`400`), block manual `Ocupada` (`400`), block state change while `EnCurso` exists (`409`), block `EnMantenimiento`/`Bloqueada` if `Confirmada` covers `HoyHotel` (`409`), block `DesactivarAsync` if `PendientePago`/`Confirmada`/`EnCurso` exists (`409`), implement SQL `IQueryable` filters & `ordenarPor` (`"numero"`, `"tarifa_asc"`, `"tarifa_desc"`, `"capacidad_asc"`, `"capacidad_desc"`), reject `fechaInicio < _reloj.HoyHotel` and `tarifaMin > tarifaMax` in `BuscarDisponiblesAsync`.
5. Harden `ClienteLN` (inject `IRelojHotel`): normalize `TipoDocumento` (`Cédula` → `Cedula`), trim all string fields in both `InsertarAsync` and `ModificarAsync`, default `Nacionalidad = "Costarricense"`, validate all SQL column max lengths, valid email format, `FechaNacimiento` adult range (`18..120` vs `HoyHotel`), fail-closed duplicate document/email checks, and update `ObtenerHistorialAsync` SQL projection to include `AjustesCheckOut` and real `SaldoPendiente`.

- [ ] **Step 4: Run tests to verify they pass**

Run: `dotnet test Hotel.Tests --filter CatalogosYClientesLNTests`
Expected: All PASS.

- [ ] **Step 5: Commit Task 3**

Run:
```powershell
git add Hotel.Dominio/InterfazLN/InterfacesLN.cs Hotel.LogicaNegocio/Servicios/ValidadorNegocio.cs Hotel.LogicaNegocio/Implementaciones/TipoHabitacionLN.cs Hotel.LogicaNegocio/Implementaciones/HabitacionLN.cs Hotel.LogicaNegocio/Implementaciones/ClienteLN.cs Hotel.Tests/CatalogosYClientesLNTests.cs
if ($LASTEXITCODE -eq 0) { git commit -m "feat(ln): harden TipoHabitacionLN, HabitacionLN and ClienteLN with defensive catalog and validation rules" }
```

---

### Task 4: Reservations, Check-in & Check-out Hardening (`ReservacionLN`)

**Files:**
- Modify: [EntidadesTipadas.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.Dominio/EntidadesTipadas/EntidadesTipadas.cs), [HotelDTOs.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.Dominio/EntidadesTipadas/HotelDTOs.cs), [InterfacesLN.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.Dominio/InterfazLN/InterfacesLN.cs), [ReservacionLN.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.LogicaNegocio/Implementaciones/ReservacionLN.cs)
- Create: `Hotel.Tests/ReservacionLNTests.cs`

**Interfaces:**
- Consumes: Task 1 (`IRelojHotel`, `OpcionesHotel`, `CalculadoraTarifas`), Task 2 (`AplicarRowVersionOriginal`), Task 3 (`ValidadorNegocio`).
- Produces:
  - Additive DTO fields: `byte[]? RowVersion` on `ETReservacion`, `ModificarReservacionRequestDTO`, `CheckInRequestDTO`, `CheckOutRequestDTO`; `decimal PorcentajeIva` on `CotizacionResponseDTO`; `string? NumeroFacturaFinal` on `EstadoCuentaReservacionDTO`.
  - `IReservacionLN.CrearReservacionAsync(CrearReservacionRequestDTO request, bool permitirEfectivo = true)`
  - `IReservacionLN.ObtenerMatrizOcupacionAsync(DateOnly fechaInicio, DateOnly fechaFin, bool anonimizarHuespedes = false)`

- [ ] **Step 1: Write failing `Hotel.Tests/ReservacionLNTests.cs`**

Assert every defensive & Review Focus scenario:
- `CrearReservacion_Retorna201_YReservaFuturaNoMarcaHabitacionReservadaHoy()`
- `CrearReservacion_ConAnticipoTarjetaSinReferencia_Retorna400_YClienteEfectivoRetorna403()`
- `BuscarAsync_FiltroHastaEsInclusivo_NoExcluyeReservasQueInicianEseDia()`
- `ModificarReservacion_BajarCostoDebajoDeLoYaPagado_Retorna409()`
- `ModificarReservacion_AmpliarNochesSinCubrir30PorCiento_RevierteAPendientePago()`
- `ModificarReservacion_ConRowVersionObsoleto_Retorna409YHaceRollback()`
- `ConfirmarReservacion_BloqueaSiHabitacionEnMantenimientoOSinAnticipo30()`
- `CancelarReservacion_MotivoLargoNoExcede500Chars_YRestauraHabitacionSoloSiNoHayOtraHoy()`
- `CheckIn_BloqueaEnLimpieza_HabitacionInactiva_YFueraDeVentanaLlegada()`
- `CheckOut_BloqueaConComandasAbiertas409_AjusteNegativoTotalNegativo400_PagoNegativo400_SaldoUnCentavo400()`
- `CheckOut_Estadia100Prepagada_CompletaEmiteNumeroFacturaFinalYPasaHabitacionAEnLimpieza()`
- `MatrizOcupacion_EtiquetaCompletadaComoOcupada_YAnonimizaHuespedesCuandoSeSolicita()`

- [ ] **Step 2: Run tests to verify they fail**

Run: `dotnet test Hotel.Tests --filter ReservacionLNTests`
Expected: FAIL.

- [ ] **Step 3: Implement DTO additions and full `ReservacionLN` hardening**

1. Add additive fields (`RowVersion`, `PorcentajeIva`, `NumeroFacturaFinal`) to `EntidadesTipadas.cs` and `HotelDTOs.cs`, and update `IReservacionLN` signatures (`permitirEfectivo = true`, `anonimizarHuespedes = false`).
2. Inject `IRelojHotel` and `OpcionesHotel` into `ReservacionLN` and apply `_opciones.PorcentajeIva` in `CotizarAsync`, `CrearReservacionAsync`, and `ModificarReservacionAsync`.
3. Enforce every rule from Spec Section 5.2 #5:
   - Include `RowVersion = r.RowVersion` in `ETReservacion` SQL projections; apply `_uow.TReservacion.AplicarRowVersionOriginal(reserva, request.RowVersion)` whenever `request.RowVersion is { Length: > 0 }`.
   - Fix `BuscarAsync`: `if (hasta.HasValue) q = q.Where(r => r.FechaInicio <= hasta.Value);`.
   - Validate horizons (`FechaInicio >= _reloj.HoyHotel`, `1..365` nights, `FechaInicio <= _reloj.HoyHotel.AddYears(2)`), lengths, fail-closed checks, SQL `GroupBy(_ => 1).Select(g => g.Sum(...))` sums (zero `.ToListAsync().Sum()`), and check EVERY `InsertarAsync`/`ModificarAsync` `Result<T>` inside transactions (`RollbackAsync()` immediately on failure).
   - Room status sync helper `SincronizarEstadoHabitacionReservaAsync(...)`: transitions `Disponible -> Reservada` ONLY when `reserva.FechaInicio <= _reloj.HoyHotel && reserva.FechaFin > _reloj.HoyHotel`; restores `Reservada -> Disponible` on cancel/move ONLY if no other `Confirmada` reservation covers `HoyHotel`.
   - `CrearReservacionAsync`: return `201 Created`; block `MetodoPagoAnticipo == Efectivo` with `403` when `!permitirEfectivo`; require `ReferenciaPagoAnticipo` for non-Cash.
   - `ModificarReservacionAsync`: block overpayment trap (`nuevoCostoTotal + totalRestaurante < pagadoPrevio` → `409`); revert `Confirmada -> PendientePago` when `pagadoPrevio < calc.MontoAnticipoRequerido`.
   - `ConfirmarReservacionAsync`: require active & available room, `FechaFin > _reloj.HoyHotel`, zero collisions, and `pagadoPrevio >= reserva.MontoAnticipoRequerido`.
   - `CancelarReservacionAsync`: use `ValidadorNegocio.AnexarObservacionSegura(...)`.
   - `RegistrarCheckInAsync`: require `Confirmada`, room `Activa` and `EstadoOperativo` in `{Disponible, Reservada}`, zero other `EnCurso` on same room, `_reloj.HoyHotel >= reserva.FechaInicio && _reloj.HoyHotel < reserva.FechaFin`, required `LlavesAsignadas` (`<= 100`).
   - `RegistrarCheckOutAsync`: require `EnCurso`, 0 open restaurant orders (`Recibido`/`EnCocina`/`EnCamino` → `409`), `AjustesCheckOut` in `-100_000m..100_000m` with `totalGeneral >= 0m`, reject `MontoPagoFinal <= 0` (`400`) after rounding, block `Efectivo` if needed (staff-only endpoint), require exact `saldoPendiente == 0m`, populate `NumeroFacturaFinal` (latest `Factura` number or `FAC-{reserva.Id:D4}-FINAL`), promote `EsClienteFrecuente` at `>= 3` completed stays, check EVERY `ModificarAsync` before `CompletarTranAsync()`.
   - `ObtenerMatrizOcupacionAsync`: up to 62 days, label `Completada` as `"Ocupada"`, clear `CodigoReservacion`/`HuespedNombre` when `anonimizarHuespedes == true`.

- [ ] **Step 4: Run tests to verify they pass**

Run: `dotnet test Hotel.Tests --filter ReservacionLNTests`
Expected: All PASS.

- [ ] **Step 5: Commit Task 4**

Run:
```powershell
git add Hotel.Dominio/EntidadesTipadas/EntidadesTipadas.cs Hotel.Dominio/EntidadesTipadas/HotelDTOs.cs Hotel.Dominio/InterfazLN/InterfacesLN.cs Hotel.LogicaNegocio/Implementaciones/ReservacionLN.cs Hotel.Tests/ReservacionLNTests.cs
if ($LASTEXITCODE -eq 0) { git commit -m "feat(ln): harden ReservacionLN transactions, RowVersion concurrency, check-in/out and date rules" }
```

---

### Task 5: Payments & Restaurant Hardening (`PagoLN`, `RestauranteLN`)

**Files:**
- Modify: [HotelDTOs.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.Dominio/EntidadesTipadas/HotelDTOs.cs), [InterfacesLN.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.Dominio/InterfazLN/InterfacesLN.cs), [PagoLN.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.LogicaNegocio/Implementaciones/PagoLN.cs), [RestauranteLN.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.LogicaNegocio/Implementaciones/RestauranteLN.cs)
- Create: `Hotel.Tests/PagosYRestauranteLNTests.cs`

**Interfaces:**
- Consumes: Task 1 (`IRelojHotel`, `OpcionesHotel`), Task 2 (`HotelTestFixture`), Task 3 (`ValidadorNegocio`).
- Produces:
  - `ComprobantePagoDTO` in `Hotel.Dominio/EntidadesTipadas/HotelDTOs.cs`: `Pago` (`ETPago`), `ReservacionId`, `CodigoReservacion`, `ClienteNombre`, `ClienteDocumento`, `HabitacionNumero`, `CostoHospedaje`, `TotalRestaurante`, `AjustesCheckOut`, `TotalGeneral`, `TotalPagadoAcumulado`, `SaldoRestante`, `ConsumosRestaurante` (`List<ETPedidoRestaurante>`)
  - `IPagoLN.RegistrarPagoAsync(ETPago dto, bool permitirEfectivo = true)`
  - `IPagoLN.ObtenerComprobanteAsync(int pagoId)` → `Task<Result<ComprobantePagoDTO>>`
  - `IRestauranteLN.DesactivarCategoriaAsync(int id)` → `Task<Result<bool>>`
  - `IRestauranteLN.ObtenerPedidoPorIdAsync(int pedidoId)` → `Task<Result<ETPedidoRestaurante>>`
  - `IRestauranteLN.ListarPedidosAsync(int? reservacionId = null, string? estado = null, DateOnly? fecha = null, int? clienteId = null, int? habitacionId = null, DateOnly? desde = null, DateOnly? hasta = null)`

- [ ] **Step 1: Write failing `Hotel.Tests/PagosYRestauranteLNTests.cs`**

Assert every defensive & Review Focus scenario:
- `Pago_MontoSubCentavo0001_Retorna400_YTarjetaSinReferenciaRetorna400()`
- `Pago_SobreReservaCompletadaOCancelada_Retorna400_YClienteEfectivoRetorna403()`
- `Pago_AutoConfirmaReservaValidaYSincronizaHabitacionSoloSiIniciaHoy_YEmiteComprobanteDetallado()`
- `Pago_BloqueaAutoConfirmacionSiHabitacionPasoAMantenimiento()`
- `Restaurante_DesactivarCategoriaConPlatillosActivos_Retorna409SinMigrarNiDesactivarHijos()`
- `Restaurante_DesactivarPlatilloEnComandaAbierta_Retorna409SugiriendoMarcarNoDisponible()`
- `Restaurante_CrearPedido_AgrupaPlatillosRepetidos_YBloqueaCategoriaInactiva()`
- `Restaurante_FechaHoraDeseada_RechazaPasada_FueraDeEstadia_YFueraDeHorario06a23()`
- `Restaurante_ModificarOCancelar_BloqueaEnCocina_YBloqueaPedidoProgramadoDentroDe15Min()`
- `Restaurante_RoomServiceExigeEnCaminoAntesDeEntregado_MesaPermiteEnCocinaAEntregado()`
- `Restaurante_ListarPedidos_FiltraPorClienteHabitacionYRangoFechasSinDesfaseMedianocheUtc()`

- [ ] **Step 2: Run tests to verify they fail**

Run: `dotnet test Hotel.Tests --filter PagosYRestauranteLNTests`
Expected: FAIL.

- [ ] **Step 3: Implement `ComprobantePagoDTO`, hardened `PagoLN`, and hardened `RestauranteLN`**

1. Add `ComprobantePagoDTO` to `HotelDTOs.cs` and update `IPagoLN` / `IRestauranteLN` in `InterfacesLN.cs`.
2. Harden `PagoLN` (inject `IRelojHotel`):
   - Round `dto.Monto` to 2 decimals first (`<= 0` or `> 1_000_000m` → `400`), reject `Efectivo` when `!permitirEfectivo` (`403`), require `ReferenciaTransaccion` (`<= 100`) for non-Cash, validate lengths (`NumeroComprobante <= 40`, `Notas <= 250`).
   - Inside `Serializable`: block `Cancelada` and `Completada` (`400`), sum restaurant & payments in SQL (`GroupBy(_ => 1).Select(...)`), fail-closed on every query, validate custom `NumeroComprobante` uniqueness (`409`), verify room active/not out of service + `FechaFin > HoyHotel` + zero collisions on auto-confirm, sync room `Reservada` only if `FechaInicio <= HoyHotel`, check every `ModificarAsync` before `CompletarTranAsync()`.
   - Implement `ObtenerComprobanteAsync(int pagoId)` projecting payment + reservation + restaurant breakdown via SQL `IQueryable`.
3. Harden `RestauranteLN` (inject `IRelojHotel`, `OpcionesHotel`):
   - `GuardarCategoriaAsync` & `DesactivarCategoriaAsync`: validate lengths, check duplicate name on both create & edit (fail-closed), and block `Activo = false` with `409 Conflict` if active dishes or open orders depend on the category (never migrate or cascade-deactivate silently!).
   - `GuardarPlatilloAsync` & `DesactivarPlatilloAsync`: validate lengths, price (`> 0..100_000m` rounded), time (`1..480`), unique active name per category, require `Categoria.Activo == true` when `dto.Activo == true`, block `DesactivarPlatilloAsync` if referenced by open `Recibido`/`EnCocina`/`EnCamino` orders (`409` suggesting `Disponible = false`).
   - `CrearPedidoAsync` & `ModificarPedidoAsync`: require `EnCurso`, aggregate duplicate `PlatilloId` lines (`Cantidad` per dish in `1..50`), validate `Platillo.Activo && Platillo.Disponible && Platillo.Categoria.Activo`, enforce `NumeroMesa` required when `!EsRoomService`, validate `FechaHoraDeseada` via `_reloj` (`>= UtcNow.AddMinutes(-5)`, local date inside `[FechaInicio, FechaFin]`, local time inside `[HoraAperturaRestaurante, HoraCierreRestaurante]`).
   - Modify/Cancel guard: require `EstadoPedido == Recibido` (`409`); if scheduled (`FechaHoraDeseada > FechaPedido.AddMinutes(30)`) and `(FechaHoraDeseada - _reloj.UtcNow) < TimeSpan.FromMinutes(_opciones.MinutosLimiteModificacionPedido)`, return `409`.
   - Strict state machine in `CambiarEstadoPedidoAsync`: `Recibido -> EnCocina`, `EnCocina -> EnCamino` (always valid; mandatory for Room Service), `EnCocina -> Entregado` (only when `!EsRoomService`), `EnCamino -> Entregado`; check `ModificarAsync` result before commit.
   - Implement `ObtenerPedidoPorIdAsync(int pedidoId)` via single SQL `IQueryable` projection (replacing `ListarPedidosAsync(reservacionId).FirstOrDefault`) and extend `ListarPedidosAsync` with `clienteId`, `habitacionId`, `desde`, `hasta` using `_reloj.RangoLocalAUtc(...)`.

- [ ] **Step 4: Run tests to verify they pass**

Run: `dotnet test Hotel.Tests --filter PagosYRestauranteLNTests`
Expected: All PASS.

- [ ] **Step 5: Commit Task 5**

Run:
```powershell
git add Hotel.Dominio/EntidadesTipadas/HotelDTOs.cs Hotel.Dominio/InterfazLN/InterfacesLN.cs Hotel.LogicaNegocio/Implementaciones/PagoLN.cs Hotel.LogicaNegocio/Implementaciones/RestauranteLN.cs Hotel.Tests/PagosYRestauranteLNTests.cs
if ($LASTEXITCODE -eq 0) { git commit -m "feat(ln): harden PagoLN and RestauranteLN anti-orphan category guards, comprobantes and schedule validation" }
```

---

### Task 6: Reports, Operational Context & SignalR Group Isolation (`ReporteLN`, `HotelHub`, `IRegistroActividadOperativa`)

**Files:**
- Modify: [HotelDTOs.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.Dominio/EntidadesTipadas/HotelDTOs.cs), [InterfacesLN.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.Dominio/InterfazLN/InterfacesLN.cs), [ReporteLN.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.LogicaNegocio/Implementaciones/ReporteLN.cs), [HotelHub.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.Api/Hubs/HotelHub.cs)
- Create: `Hotel.Api/Servicios/RegistroActividadOperativa.cs`, `Hotel.Tests/ReportesYSignalRTests.cs`

**Interfaces:**
- Consumes: Task 1 (`IRelojHotel`), Task 2 (`HotelTestFixture`).
- Produces:
  - Additive fields on `DashboardKpiDTO`: `int HabitacionesBloqueadas`, `int HabitacionesInactivas`
  - New DTOs in `HotelDTOs.cs`: `OcupacionDiaResumenDTO`, `OcupacionHabitacionResumenDTO`, `ReporteOcupacionPeriodoDTO`, `EventoOperativoDTO`, `AlertaOperativaDTO`, `ContextoOperativoDTO`
  - `IReporteLN.ObtenerOcupacionPeriodoAsync(DateOnly fechaInicio, DateOnly fechaFin)` → `Task<Result<ReporteOcupacionPeriodoDTO>>`
  - `IReporteLN.ObtenerPlatillosMasSolicitadosAsync(int top = 10, DateOnly? fechaInicio = null, DateOnly? fechaFin = null)`
  - `IReporteLN.ObtenerContextoOperativoAsync(string rol, int? clienteId, IEnumerable<EventoOperativoDTO> eventosRecientes)` → `Task<Result<ContextoOperativoDTO>>`
  - `Hotel.Api.Servicios.IRegistroActividadOperativa`: `void Registrar(EventoOperativoDTO evento)`, `IReadOnlyList<EventoOperativoDTO> ObtenerRecientes(int cantidad = 25, int? clienteId = null)`
  - `Hotel.Api.Hubs.INotificadorTiempoReal`:
    - `Task NotificarCatalogoAsync(string evento, string modulo, string accion, int? entidadId, string resumen, string? usuario = null, string? rol = null)` (sends refresh to `"catalogo"` + `EventoOperativoRegistrado` to `"staff"`)
    - `Task NotificarOperacionClienteAsync(string[] eventos, string modulo, string accion, int? entidadId, int? clienteId, string resumen, string? usuario = null, string? rol = null, bool incluirDashboard = true)` (sends `DashboardActualizado` to `"staff"` only, reservation/order events to `"staff"` + `"cliente:{clienteId}"`, never `Clients.All`)
    - Keep `Task NotificarAsync(string evento, object? payload = null)` temporarily in Task 6 (routing to `"staff"` instead of `Clients.All`) so existing controllers compile cleanly until Task 7 migrates every controller and removes the legacy overload.

- [ ] **Step 1: Write failing `Hotel.Tests/ReportesYSignalRTests.cs`**

Assert:
- `DashboardKpis_SumaIngresosDelMesEnSql_EIncluyeBloqueadasEInactivas()`
- `OcupacionPeriodo_AplicaPrioridadOcupadaSobreMantenimiento_ExcluyePendientePagoDeReservadas_YCalculaPorcentajesExactos()`
- `ReporteIngresos_UsaLimitesLocalAUtcSinPerderPagosNocturnos()`
- `PlatillosTop_RespetaFiltroFechasYTopClamp()`
- `ContextoOperativo_ClienteSoloVeSusDatosYEventosPropios_StaffVeAlertasYKpis()`
- `SignalRNotificador_EnrutaDashboardSoloAStaff_YOperacionClienteSoloAStaffYGrupoPropio()` (using lightweight fake `IHubContext<HotelHub>` verifying exact `Group(...)` names and asserting `Clients.All` is never called!)

- [ ] **Step 2: Run tests to verify they fail**

Run: `dotnet test Hotel.Tests --filter ReportesYSignalRTests`
Expected: FAIL.

- [ ] **Step 3: Implement new DTOs, `ReporteLN`, `RegistroActividadOperativa`, and group-isolated `HotelHub`/`SignalRNotificador`**

1. Add the new DTOs and `DashboardKpiDTO` fields to `HotelDTOs.cs` and update `IReporteLN` in `InterfacesLN.cs`.
2. Update `ReporteLN` (inject `IRelojHotel`):
   - `ObtenerDashboardKpisAsync`: sum monthly payments via `GroupBy(_ => 1).Select(g => g.Sum(p => p.Monto))` in SQL using `_reloj.RangoLocalAUtc(primerDiaMes, ultimoDiaMes)`; populate `HabitacionesBloqueadas` and `HabitacionesInactivas`.
   - `ObtenerOcupacionPeriodoAsync`: implement exact spec Section 5.2 #8 priority (`Ocupada` > `FueraDeServicio` > `Reservada` > `Disponible`) and formulas (`NochesDisponiblesTotales`, `PorcentajeOcupacionPeriodo`, `PorcentajeCompromisoPeriodo`, `ResumenPorDia`, `DetallePorHabitacion`), validating `fechaInicio <= fechaFin` and max 366 days.
   - `ObtenerResumenMensualAsync`: validate `anio` in `2000..2100`.
   - `ObtenerReporteIngresosAsync`: convert `[fechaInicio, fechaFin]` via `_reloj.RangoLocalAUtc(...)`.
   - `ObtenerPlatillosMasSolicitadosAsync`: clamp `top` to `1..100` (if `<= 0` → `10`, if `> 100` → `100`), apply optional `[fechaInicio, fechaFin]` via `_reloj.RangoLocalAUtc`.
   - `ObtenerContextoOperativoAsync`: return role-scoped `ContextoOperativoDTO` (staff gets KPIs + actionable alerts + up to 25 recent events; `Cliente` gets ONLY own reservations/orders/balance + own filtered events).
3. Create `Hotel.Api/Servicios/RegistroActividadOperativa.cs` (thread-safe bounded `ConcurrentQueue`/locked circular buffer of 100 `EventoOperativoDTO`).
4. Refactor `Hotel.Api/Hubs/HotelHub.cs`:
   - Decorate `HotelHub` with `[Authorize]`.
   - In `OnConnectedAsync`, add connection to `"catalogo"`, plus `"staff"` if `Administrador`/`Recepcionista`, or `"cliente:{clienteId}"` if `Cliente` with valid `cliente_id` claim.
   - Implement `SignalRNotificador` recording every event in `IRegistroActividadOperativa` and routing strictly by SignalR groups (zero `Clients.All` calls!). Keep `EventosTiempoReal` constants + add `EventoOperativoRegistrado = "EventoOperativoRegistrado"`.

- [ ] **Step 4: Run tests to verify they pass**

Run: `dotnet test Hotel.Tests --filter ReportesYSignalRTests`
Expected: All PASS.

- [ ] **Step 5: Commit Task 6**

Run:
```powershell
git add Hotel.Dominio/EntidadesTipadas/HotelDTOs.cs Hotel.Dominio/InterfazLN/InterfacesLN.cs Hotel.LogicaNegocio/Implementaciones/ReporteLN.cs Hotel.Api/Hubs/HotelHub.cs Hotel.Api/Servicios/RegistroActividadOperativa.cs Hotel.Tests/ReportesYSignalRTests.cs
if ($LASTEXITCODE -eq 0) { git commit -m "feat(reports,signalr): add period occupancy report, operational context and group-isolated SignalR hub" }
```

---

### Task 7: Auth Hardening, JWT Bearer + Immediate Revocation & API Controllers Security

**Files:**
- Modify: [HotelDTOs.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.Dominio/EntidadesTipadas/HotelDTOs.cs), [InterfacesLN.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.Dominio/InterfazLN/InterfacesLN.cs), [AuthLN.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.LogicaNegocio/Implementaciones/AuthLN.cs), [Hotel.Api.csproj](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.Api/Hotel.Api.csproj), [appsettings.json](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.Api/appsettings.json), [appsettings.Development.json](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.Api/appsettings.Development.json), [Program.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.Api/Program.cs), and all 10 files in `Hotel.Api/Controllers/`
- Create: `Hotel.Api/Servicios/JwtTokenService.cs`

**Interfaces:**
- Consumes: Tasks 1–6 (all hardened LN interfaces, `SeguridadHelper`, `INotificadorTiempoReal`, `IRegistroActividadOperativa`).
- Produces:
  - Additive fields on `LoginResponseDTO`: `string Token`, `DateTime ExpiraUtc`
  - `IAuthLN.CambiarEstadoAsync(int usuarioId, bool activo, int? actorUsuarioId = null)`
  - `IAuthLN.EsUsuarioActivoAsync(int usuarioId)` → `Task<bool>`
  - `Hotel.Api.Servicios.IJwtTokenService`: `(string Token, DateTime ExpiraUtc) GenerarToken(LoginResponseDTO sesion)`
  - `public partial class Program { }` in `Hotel.Api/Program.cs` (exposes entry point for `WebApplicationFactory<Program>` in Task 8)
  - New/updated REST routes: `PUT/DELETE /api/restaurante/categorias/{id}`, `PUT /api/restaurante/platillos/{id}`, `GET /api/pagos/{id}/comprobante`, `GET /api/reportes/ocupacion-periodo`, `GET /api/reportes/contexto-operativo`, expanded query filters on `GET /api/habitaciones`, `GET /api/habitaciones/disponibles`, `GET /api/restaurante/pedidos`, `GET /api/reportes/platillos-top`.

- [ ] **Step 1: Add `Microsoft.AspNetCore.Authentication.JwtBearer` `10.0.15` to `Hotel.Api` and harden `AuthLN`**

1. Update `Hotel.Api/Hotel.Api.csproj` adding `Microsoft.AspNetCore.Authentication.JwtBearer` version `10.0.15`.
2. Add `Token` and `ExpiraUtc` to `LoginResponseDTO`, update `IAuthLN` (`CambiarEstadoAsync` with optional `actorUsuarioId`, plus `EsUsuarioActivoAsync(int usuarioId)`).
3. Harden `AuthLN` (inject `IRelojHotel`):
   - `LoginAsync`: verify with `SeguridadHelper.VerifyPassword(..., out bool needsRehash)`; if `needsRehash`, rehash to PBKDF2 and persist via `TUsuario.ModificarAsync` before returning OK.
   - `RegistrarHuespedAsync`: validate `Username` (`3..50`, `^[a-zA-Z0-9._-]+$`), `Password` (`6..100`), email (`ValidadorNegocio.EsEmailValido`), normalize `TipoDocumento` (`Cédula` → `Cedula`), validate all lengths, fail-closed duplicate checks, store PBKDF2 hash.
   - `CrearUsuarioAsync`: validate `Username`/`Password` (`6..100`)/`NombreCompleto` (`<= 120`)/`Rol`; if `Rol == Cliente` require `ClienteId.HasValue`, verify `Cliente` exists (`404`) and no active `Usuario` already linked to that `ClienteId` (`409`); if staff role force `ClienteId = null`.
   - `CambiarEstadoAsync`: block `actorUsuarioId == usuarioId && !activo` (`409`); if deactivating an `Administrador`, verify at least 1 other active `Administrador` remains (`409`, fail-closed).
   - `EsUsuarioActivoAsync(int usuarioId)`: single `IQueryable` projection `q.Where(u => u.Id == usuarioId).Select(u => u.Activo)` returning `true` only if found and active.

- [ ] **Step 2: Implement `JwtTokenService`, `Program.cs` Auth/Validation/Swagger/DI pipeline, and `ApiControllerBase` claim helpers**

1. Add `JwtSettings` (`Key`, `Issuer`, `Audience`, `ExpirationMinutes`) and `HotelSettings` (`TimeZoneId`, `PorcentajeIva`, `HoraAperturaRestaurante`, `HoraCierreRestaurante`, `MinutosLimiteModificacionPedido`) sections to `Hotel.Api/appsettings.json` and `appsettings.Development.json`.
2. Create `Hotel.Api/Servicios/JwtTokenService.cs` signing HS256 JWTs with claims `sub`, `unique_name`, `name`, `role`, and optional `cliente_id`.
3. Update `Hotel.Api/Program.cs`:
   - Register `OpcionesHotel`, `IRelojHotel`/`RelojHotel`, `IJwtTokenService`/`JwtTokenService`, `IRegistroActividadOperativa`/`RegistroActividadOperativa`.
   - Configure `AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(...)` with `OnMessageReceived` (extract `access_token` for `/hubs/hotel`) and `OnTokenValidated` (resolve `IAuthLN` from `HttpContext.RequestServices` and call `EsUsuarioActivoAsync(usuarioId)` → `context.Fail(...)` if inactive).
   - Configure `ApiBehaviorOptions.InvalidModelStateResponseFactory` to return `BadRequestObjectResult(Result<object>.Fail(mensaje, 400))`.
   - Configure global exception handler to serialize with `new JsonSerializerOptions(JsonSerializerDefaults.Web)` (camelCase).
   - Configure Swagger Bearer security definition + requirement.
   - Call `app.UseAuthentication();` BEFORE `app.UseAuthorization();`; guard `if (!app.Environment.IsDevelopment()) app.UseHttpsRedirection();`.
   - Add `public partial class Program { }` at bottom of `Program.cs`.
4. Update `ApiControllerBase`: map `401`, `403`, `404`, `409`, `422`, `500`, default `400`, and provide protected helpers `ObtenerUsuarioId()`, `ObtenerUsername()`, `ObtenerRol()`, `ObtenerClienteId()`, `EsCliente()`.

- [ ] **Step 3: Apply full Authorization, Ownership Isolation & Structured SignalR Routing across all 10 API controllers**

1. `HealthController`: `[AllowAnonymous]`, inject `IUnidadTrabajoEF` (zero `HotelContext` reference!), call `_uow.PuedeConectarAsync()`.
2. `AuthController`: `[AllowAnonymous]` on `login` and `registro` (attach `Token`/`ExpiraUtc` via `IJwtTokenService` on success); `[Authorize(Roles = "Administrador")]` on `GET/POST /usuarios` and `PATCH /usuarios/{id}/estado` (pass `ObtenerUsuarioId()`).
3. `TiposHabitacionController`: `[Authorize]` class-level; `[Authorize(Roles = "Administrador")]` on `POST`/`PUT`/`DELETE`; notify via `NotificarCatalogoAsync`.
4. `HabitacionesController`: `[Authorize]` class-level; `[Authorize(Roles = "Administrador")]` on `POST`/`PUT`/`DELETE`; `[Authorize(Roles = "Administrador,Recepcionista")]` on `PATCH /{id}/estado`; expose new optional query params on `GET` and `GET /disponibles`; notify via `NotificarCatalogoAsync`.
5. `ClientesController`: `[Authorize]` class-level; `[Authorize(Roles = "Administrador,Recepcionista")]` on `GET /`, `POST /`, **`PUT /{id}`**; on `GET /{id}` and `GET /{id}/historial`, if `EsCliente()` and `ObtenerClienteId() != id` return `403`.
6. `ReservacionesController`: `[Authorize]` class-level; `[Authorize(Roles = "Administrador,Recepcionista")]` on `confirmar`, `checkin`, `checkout`; for `Cliente` role: force `clienteId = ObtenerClienteId()` on `GET /`, reject `403` if creating/reading/editing/canceling/viewing `estado-cuenta` for another `ClienteId`, pass `permitirEfectivo: !EsCliente()` to `CrearReservacionAsync`, pass `anonimizarHuespedes: EsCliente()` to `ObtenerMatrizOcupacionAsync`; emit notifications via `NotificarOperacionClienteAsync` passing the reservation's `ClienteId`.
7. `PagosController`: `[Authorize]` class-level; add `GET /{id:int}/comprobante`; for `Cliente` role verify reservation ownership (`403` if not theirs) and pass `permitirEfectivo: !EsCliente()` to `RegistrarPagoAsync`; notify via `NotificarOperacionClienteAsync`.
8. `RestauranteController`: `[Authorize]` class-level; `[Authorize(Roles = "Administrador")]` on `POST/PUT/DELETE /categorias*` and `POST/PUT/DELETE /platillos*`; `[Authorize(Roles = "Administrador,Recepcionista")]` on `PATCH /pedidos/{id}/estado`; expand `GET /pedidos` query params (`clienteId`, `habitacionId`, `desde`, `hasta`); for `Cliente` role enforce ownership (`403` on foreign reservation/order) and force `clienteId = ObtenerClienteId()` on `GET /pedidos`; notify via `NotificarCatalogoAsync` / `NotificarOperacionClienteAsync`.
9. `ReportesController`: `[Authorize]` class-level; `[Authorize(Roles = "Administrador,Recepcionista")]` on `dashboard`, `ocupacion-mensual/{anio}`, new `ocupacion-periodo`, `ingresos`, `platillos-top` (with optional `fechaInicio`/`fechaFin`); authenticated (all roles) on new `GET /contexto-operativo` passing `ObtenerRol()`, `ObtenerClienteId()`, and `_registroActividad.ObtenerRecientes(...)`.

- [ ] **Step 4: Build solution and verify existing unit tests still pass**

Run: `dotnet build Hotel.sln -v minimal; if ($LASTEXITCODE -eq 0) { dotnet test Hotel.Tests }`
Expected: `0 Errors, 0 Warnings`; all existing unit tests PASS.

- [ ] **Step 5: Commit Task 7**

Run:
```powershell
git add Hotel.Dominio/EntidadesTipadas/HotelDTOs.cs Hotel.Dominio/InterfazLN/InterfacesLN.cs Hotel.LogicaNegocio/Implementaciones/AuthLN.cs Hotel.Api/Hotel.Api.csproj Hotel.Api/appsettings.json Hotel.Api/appsettings.Development.json Hotel.Api/Program.cs Hotel.Api/Servicios/JwtTokenService.cs Hotel.Api/Controllers/
if ($LASTEXITCODE -eq 0) { git commit -m "feat(api,auth): add JWT Bearer auth, immediate revocation, PBKDF2 migration, role ownership and new endpoints" }
```

---

### Task 8: End-to-End API Security, Ownership & Integration Tests (`Hotel.Tests`)

**Files:**
- Create: `Hotel.Tests/Infraestructura/HotelApiFactory.cs`, `Hotel.Tests/ApiSeguridadIntegrationTests.cs`

**Interfaces:**
- Consumes: Tasks 1–7 (`Program`, `SqliteHotelContext`, `RelojFalso`, all API endpoints).
- Produces: End-to-end integration test coverage of the real ASP.NET Core HTTP pipeline.

- [ ] **Step 1: Create `Hotel.Tests/Infraestructura/HotelApiFactory.cs` and write `Hotel.Tests/ApiSeguridadIntegrationTests.cs`**

Configure `HotelApiFactory : WebApplicationFactory<Program>` replacing `HotelContext` with a shared in-memory `SqliteHotelContext` (with `RowVersion` trigger and deterministic seeded admin, receptionist, 2 guests, rooms, active reservation, dish) and replacing `IRelojHotel` with `RelojFalso`.

Write tests in `Hotel.Tests/ApiSeguridadIntegrationTests.cs` verifying:
- `EndpointsProtegidos_SinToken_Retornan401_YHealthEsPublico200()`
- `LoginConHashLegacySha256_RetornaJwtValido_YActualizaHashAPbkdf2EnBd()`
- `DesactivarUsuarioConJwtActivo_RechazaSiguientePeticionInmediatamenteCon401()`
- `AdminNoPuedeDesactivarseASiMismo_NiDesactivarUltimoAdmin_Retorna409()`
- `CrearUsuarioClienteSinClienteId_Retorna400()`
- `Cliente_NoPuedeLlamarPutClientes_NiCrearUsuarios_NiGestionarCatalogos_Retorna403()`
- `Cliente_NoPuedeConsultarPagarNiPedirSobreReservaDeOtroHuesped_Retorna403()`
- `Cliente_NoPuedePagarEnEfectivo_Retorna403()`
- `Cliente_MatrizOcupacionAnonimizaNombresYCodigosDeTerceros()`
- `ModificarReservacion_ConRowVersionObsoletoViaHttp_Retorna409()`
- `ModelStateInvalido_Retorna400EnvueltoEnResultCamelCaseConSuccessFalse()`
- `ContextoOperativo_StaffRecibeAlertasYActividad_ClienteRecibeSoloLoPropio()`
- `ReporteOcupacionPeriodo_YComprobantePago_Retornan200ConDesgloseEsperado()`

- [ ] **Step 2: Run full test suite and fix any integration issues uncovered**

Run: `dotnet test Hotel.Tests -v normal`
Expected: Every test in `Hotel.Tests` (all 7 test classes) PASSES with 0 failures.

- [ ] **Step 3: Commit Task 8**

Run:
```powershell
git add Hotel.Tests/Infraestructura/HotelApiFactory.cs Hotel.Tests/ApiSeguridadIntegrationTests.cs
if ($LASTEXITCODE -eq 0) { git commit -m "test(api): add WebApplicationFactory integration tests for JWT auth, revocation, ownership and concurrency" }
```

---

### Task 9: Minimal WinForms Auth & Stability Bridge + Live Verification Against `hotel_db`

**Files:**
- Modify: [HotelClientModels.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.WindowsForms/Models/HotelClientModels.cs), [HotelApiClient.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.WindowsForms/Services/HotelApiClient.cs), [HotelRealtimeService.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.WindowsForms/Services/HotelRealtimeService.cs), [HotelControllers.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.WindowsForms/Controllers/HotelControllers.cs), [FrmLogin.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.WindowsForms/Views/FrmLogin.cs), [FrmPrincipal.cs](file:///c:/Users/csoli/OneDrive/Escritorio/HotelProyecto/Hotel.WindowsForms/Views/FrmPrincipal.cs)

**Interfaces:**
- Consumes: Task 7 (`LoginResponseDTO.Token`, `ExpiraUtc`, JWT Bearer on API + SignalR `access_token`), Task 1 (`Result<T>` default `Success = false`).
- Produces:
  - `HotelApiClient.EstablecerToken(string? token)` / `LimpiarToken()`
  - `HotelRealtimeService.ConectarAsync(string apiBaseUrl, string? jwtToken = null)`
  - `HotelAppContext.IniciarSesion(LoginResponseModel sesion)` / `CerrarSesion()`

- [ ] **Step 1: Update `HotelClientModels.cs`, `HotelApiClient.cs`, and `HotelRealtimeService.cs`**

1. Add `Token` (`string`), `ExpiraUtc` (`DateTime`) to `LoginResponseModel` and `HabitacionesBloqueadas` (`int`) to `DashboardKpiModel` in `HotelClientModels.cs`.
2. In `HotelApiClient.cs`:
   - Make `_http` mutable (disposing & recreating a fresh `HttpClient` ONLY when `ActualizarBaseUrl(string nuevaUrl)` receives a valid URI different from current `BaseUrl`, avoiding the `.NET HttpClient` `InvalidOperationException` on retry/re-login!). If `nuevaUrl` is invalid, keep existing client or return a clear error on request without crashing.
   - Add `EstablecerToken(string? token)` and `LimpiarToken()` applying `AuthenticationHeaderValue("Bearer", token)` cleanly across client recreations.
   - Add `catch (TaskCanceledException)` to `PutAsync`, `PatchAsync`, and `DeleteAsync`.
   - Harden `DeserializarRespuestaAsync<T>`: parse via `JsonDocument` first to verify `"success"` exists (case-insensitive) before accepting `JsonSerializer.Deserialize<Result<T>>`; if `!response.IsSuccessStatusCode` and the body is not a `Result<T>`, always return `Result<T>.Fail(...)` (never `Success = true`!).
3. In `HotelRealtimeService.cs`: update `ConectarAsync(string apiBaseUrl, string? jwtToken = null)` passing `options.AccessTokenProvider = () => Task.FromResult(jwtToken)` inside `.WithUrl(hubUrl, options => ...)`.

- [ ] **Step 2: Wire token lifecycle & clean SignalR unsubscription in `HotelControllers.cs`, `FrmLogin.cs`, and `FrmPrincipal.cs`**

1. In `HotelAppContext` (`HotelControllers.cs`): add `IniciarSesion(LoginResponseModel sesion)` (sets `SesionActual` + calls `Api.EstablecerToken(sesion.Token)`) and `CerrarSesion()` (clears `SesionActual` + calls `Api.LimpiarToken()`).
2. In `FrmLogin.cs`: wrap `ActualizarBaseUrl` safely, call `_app.IniciarSesion(sesion)` in `AbrirPrincipal`, and `_app.CerrarSesion()` after `frmPrincipal.ShowDialog()` exits.
3. In `FrmPrincipal.cs`: pass `_app.SesionActual?.Token` to `_app.Realtime.ConectarAsync(_app.Api.BaseUrl, _app.SesionActual?.Token)` and unsubscribe the 4 SignalR event handlers (`-=`) in `FrmPrincipal_FormClosing` before `DisposeAsync()`.

- [ ] **Step 3: Run complete verification (build + tests + vulnerability check + live API smoke test against `hotel_db`)**

Run:
```powershell
dotnet build Hotel.sln -v minimal
if ($LASTEXITCODE -eq 0) { dotnet test Hotel.Tests -v minimal }
if ($LASTEXITCODE -eq 0) { dotnet list Hotel.sln package --vulnerable --include-transitive }
```
Then launch `Hotel.Api` briefly on `http://localhost:5295` and run an automated smoke script against local `SQLEXPRESS` `hotel_db`:
- `GET /api/health` → `200`, `baseDatosConectada == true`
- `GET /api/habitaciones` without token → `401`
- `POST /api/auth/login` (`admin`/`admin123`) → `200` with non-empty `token` (and verify DB upgraded `admin` hash to `PBKDF2$100000$...`)
- `GET /api/reportes/ocupacion-periodo?fechaInicio=...&fechaFin=...` with Bearer token → `200`
- `GET /api/reportes/contexto-operativo` with Bearer token → `200`
- Stop the test `Hotel.Api` process cleanly.

- [ ] **Step 4: Commit Task 9**

Run:
```powershell
git add Hotel.WindowsForms/Models/HotelClientModels.cs Hotel.WindowsForms/Services/HotelApiClient.cs Hotel.WindowsForms/Services/HotelRealtimeService.cs Hotel.WindowsForms/Controllers/HotelControllers.cs Hotel.WindowsForms/Views/FrmLogin.cs Hotel.WindowsForms/Views/FrmPrincipal.cs
if ($LASTEXITCODE -eq 0) { git commit -m "fix(winforms): wire JWT Bearer auth for API/SignalR and fix HttpClient BaseAddress crash" }
```

*(Note: Wait to stage only these exact files if any of them have prior uncommitted user edits — verify `git diff` carefully before committing Task 9 so we never accidentally discard user UI edits.)*
