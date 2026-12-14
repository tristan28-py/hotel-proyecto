using System.Globalization;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Hotel.AccesoDatos.Contexto;
using Hotel.AccesoDatos.Implementaciones;
using Hotel.Api.Hubs;
using Hotel.Api.Servicios;
using Hotel.Dominio.InterfazAD;
using Hotel.Dominio.InterfazLN;
using Hotel.Dominio.ReglasNegocio;
using Hotel.LogicaNegocio.Implementaciones;
using Hotel.LogicaNegocio.Mappers;
using Hotel.LogicaNegocio.Servicios;
using Hotel.Utilitario;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

var culturaCr = (CultureInfo)new CultureInfo("es-CR").Clone();
culturaCr.NumberFormat.CurrencySymbol = "₡";
culturaCr.NumberFormat.CurrencyDecimalSeparator = ".";
culturaCr.NumberFormat.CurrencyGroupSeparator = ",";
culturaCr.NumberFormat.CurrencyPositivePattern = 0;
culturaCr.NumberFormat.CurrencyNegativePattern = 1;
CultureInfo.DefaultThreadCurrentCulture = culturaCr;
CultureInfo.DefaultThreadCurrentUICulture = culturaCr;

var builder = WebApplication.CreateBuilder(args);

var jsonWebOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);

// Cadena de conexión externa (appsettings.json / Azure App Service Connection Strings / appsettings.Development.json)
string connectionString = builder.Configuration.GetConnectionString("HotelConnection")
    ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'HotelConnection'.");

builder.Services.AddDbContext<HotelContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddAutoMapper(cfg => cfg.AddProfile<AutoMapperProfile>());

// Configuración de negocio (OpcionesHotel) con validación de límites al arranque
var opcionesHotel = builder.Configuration.GetSection("HotelSettings").Get<OpcionesHotel>() ?? new OpcionesHotel();
if (opcionesHotel.PorcentajeIva < 0m || opcionesHotel.PorcentajeIva > 0.30m)
    throw new InvalidOperationException("HotelSettings:PorcentajeIva debe estar entre 0 y 0.30.");
if (opcionesHotel.HoraAperturaRestaurante >= opcionesHotel.HoraCierreRestaurante)
    throw new InvalidOperationException("HotelSettings:HoraAperturaRestaurante debe ser menor que HoraCierreRestaurante.");
if (opcionesHotel.MinutosLimiteModificacionPedido <= 0)
    throw new InvalidOperationException("HotelSettings:MinutosLimiteModificacionPedido debe ser mayor que cero.");

builder.Services.AddSingleton(opcionesHotel);
builder.Services.AddSingleton<IRelojHotel, RelojHotel>();

// Configuración JWT Bearer
var jwtSettings = builder.Configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>() ?? new JwtSettings();
if (string.IsNullOrWhiteSpace(jwtSettings.Key) ||
    jwtSettings.Key.Length < 32 ||
    Encoding.UTF8.GetByteCount(jwtSettings.Key) < 32)
{
    throw new InvalidOperationException("JwtSettings:Key debe tener al menos 32 caracteres/bytes.");
}
if (builder.Environment.IsProduction() &&
    (jwtSettings.Key.Contains("ReemplazarClaveSecretaEnProduccion", StringComparison.OrdinalIgnoreCase) ||
     jwtSettings.Key.Contains("DevSecretKey", StringComparison.OrdinalIgnoreCase) ||
     jwtSettings.Key.Contains("TU_CLAVE", StringComparison.OrdinalIgnoreCase)))
{
    throw new InvalidOperationException(
        "JwtSettings:Key contiene un valor de plantilla inseguro para Production. Configure una clave secreta fuerte mediante la variable de entorno JwtSettings__Key o Azure Key Vault.");
}
if (string.IsNullOrWhiteSpace(jwtSettings.Issuer))
    throw new InvalidOperationException("JwtSettings:Issuer es obligatorio.");
if (string.IsNullOrWhiteSpace(jwtSettings.Audience))
    throw new InvalidOperationException("JwtSettings:Audience es obligatorio.");
if (jwtSettings.ExpirationMinutes <= 0)
    throw new InvalidOperationException("JwtSettings:ExpirationMinutes debe ser mayor que cero.");

builder.Services.AddSingleton(jwtSettings);
builder.Services.AddSingleton<IJwtTokenService, JwtTokenService>();

// Inyección de dependencias (Arquitectura Limpia)
builder.Services.AddScoped<IUnidadTrabajoEF, UnidadTrabajoEF>();
builder.Services.AddScoped<ITipoHabitacionLN, TipoHabitacionLN>();
builder.Services.AddScoped<IHabitacionLN, HabitacionLN>();
builder.Services.AddScoped<IClienteLN, ClienteLN>();
builder.Services.AddScoped<IReservacionLN, ReservacionLN>();
builder.Services.AddScoped<IPagoLN, PagoLN>();
builder.Services.AddScoped<IRestauranteLN, RestauranteLN>();
builder.Services.AddScoped<IReporteLN, ReporteLN>();
builder.Services.AddScoped<IAuthLN, AuthLN>();

builder.Services.AddSignalR();
builder.Services.AddSingleton<IRegistroActividadOperativa>(_ => new RegistroActividadOperativa());
builder.Services.AddSingleton<INotificadorTiempoReal, SignalRNotificador>();

const string MensajeCuentaInactiva = "La cuenta de usuario se encuentra inactiva.";

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtSettings.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30),
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            NameClaimType = JwtRegisteredClaimNames.UniqueName,
            RoleClaimType = "role"
        };

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                string? accessToken = context.Request.Query["access_token"];
                PathString path = context.HttpContext.Request.Path;
                if (!string.IsNullOrEmpty(accessToken) &&
                    path.StartsWithSegments("/hubs/hotel"))
                {
                    context.Token = accessToken;
                }
                return Task.CompletedTask;
            },
            OnTokenValidated = async context =>
            {
                string? sub = context.Principal?.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                    ?? context.Principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (!int.TryParse(sub, NumberStyles.Integer, CultureInfo.InvariantCulture, out int usuarioId) ||
                    usuarioId <= 0)
                {
                    context.Fail("Token sin identificador de usuario válido.");
                    return;
                }

                var authLn = context.HttpContext.RequestServices.GetRequiredService<IAuthLN>();
                bool activo = await authLn.EsUsuarioActivoAsync(usuarioId);
                if (!activo)
                {
                    context.Fail(MensajeCuentaInactiva);
                }
            },
            OnChallenge = async context =>
            {
                if (context.Request.Path.StartsWithSegments("/hubs/hotel"))
                    return;

                context.HandleResponse();
                if (context.Response.HasStarted)
                    return;

                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.Headers.Append("WWW-Authenticate", "Bearer");
                context.Response.ContentType = "application/json; charset=utf-8";

                string mensaje = string.Equals(
                    context.AuthenticateFailure?.Message,
                    MensajeCuentaInactiva,
                    StringComparison.Ordinal)
                    ? MensajeCuentaInactiva
                    : "No autorizado. Debe iniciar sesión con un token válido.";

                var payload = Result<object>.Fail(mensaje, StatusCodes.Status401Unauthorized);
                await context.Response.WriteAsync(JsonSerializer.Serialize(payload, jsonWebOptions));
            },
            OnForbidden = async context =>
            {
                if (context.Request.Path.StartsWithSegments("/hubs/hotel") || context.Response.HasStarted)
                    return;

                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                context.Response.ContentType = "application/json; charset=utf-8";
                var payload = Result<object>.Fail(
                    "No tiene permisos suficientes para acceder a este recurso.",
                    StatusCodes.Status403Forbidden);
                await context.Response.WriteAsync(JsonSerializer.Serialize(payload, jsonWebOptions));
            }
        };
    });

builder.Services.AddAuthorization();

builder.Services
    .AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var errores = context.ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage)
                    ? "Uno o más parámetros enviados tienen un formato inválido."
                    : e.ErrorMessage)
                .Distinct()
                .ToList();

            string mensaje = errores.Count > 0
                ? string.Join(" ", errores)
                : "La solicitud contiene datos inválidos.";

            return new BadRequestObjectResult(
                Result<object>.Fail(mensaje, StatusCodes.Status400BadRequest));
        };
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Hotel Management API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Autenticación JWT Bearer. Ingrese el token obtenido en /api/auth/login."
    });
    c.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});

string[] allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsHotel", policy =>
    {
        if (allowedOrigins.Length > 0)
        {
            policy.WithOrigins(allowedOrigins)
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
        }
        else if (builder.Environment.IsDevelopment())
        {
            policy.AllowAnyOrigin()
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        }
    });
});

var app = builder.Build();

// Manejador global de excepciones para respuestas claras en JSON camelCase
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/json; charset=utf-8";
        var res = Result<object>.Fail("Ocurrió un error interno inesperado en el servidor.", 500);
        await context.Response.WriteAsync(JsonSerializer.Serialize(res, jsonWebOptions));
    });
});

// Redirigir /Hotel.Api -> /Hotel.Api/ para que rutas relativas (./styles.css, ./app.js, ./api/...) resuelvan bien en IIS
app.Use(async (context, next) =>
{
    if (context.Request.PathBase.HasValue && !context.Request.Path.HasValue)
    {
        context.Response.Redirect(context.Request.PathBase.Value + "/" + context.Request.QueryString);
        return;
    }
    await next();
});

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("v1/swagger.json", "Hotel Management API v1");
    c.RoutePrefix = "swagger";
});

app.UseCors("CorsHotel");

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<HotelHub>("/hubs/hotel");

app.Run();

public partial class Program { }
