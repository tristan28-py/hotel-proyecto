using System.Text.Json;
using Hotel.Dominio.ReglasNegocio;
using Hotel.LogicaNegocio.Mappers;
using Hotel.LogicaNegocio.Servicios;
using Hotel.Tests.Infraestructura;
using Hotel.Utilitario;
using Xunit;

namespace Hotel.Tests
{
    public class DominioYUtilidadesTests
    {
        [Fact]
        public void Result_DefaultConstructor_YDeserializacionProblemDetails_RetornaSuccessFalse()
        {
            var r = new Result<string>();
            Assert.False(r.Success);
            Assert.Equal(500, r.StatusCode);

            var problem = JsonSerializer.Deserialize<Result<string>>(
                "{\"title\":\"One or more validation errors occurred.\",\"status\":400}",
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            Assert.NotNull(problem);
            Assert.False(problem!.Success);
        }

        [Fact]
        public void Result_OkYFail_ConservanContrato()
        {
            var ok = Result<string>.Ok("dato", 201);
            Assert.True(ok.Success);
            Assert.Equal("dato", ok.Data);
            Assert.Equal(string.Empty, ok.Error);
            Assert.Equal(201, ok.StatusCode);

            var fail = Result<string>.Fail("error", 409);
            Assert.False(fail.Success);
            Assert.Null(fail.Data);
            Assert.Equal("error", fail.Error);
            Assert.Equal(409, fail.StatusCode);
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
        public void SeguridadHelper_SaltAleatorio_YRechazoDeEntradasInvalidas()
        {
            string hash1 = SeguridadHelper.HashPassword("MismaClave123!");
            string hash2 = SeguridadHelper.HashPassword("MismaClave123!");
            Assert.NotEqual(hash1, hash2);

            const string legacyAdminHash = "573A9E4FF687BC0104427E921407309A2DBE2FF5563A360056F0B8D45CBCE3C1";
            Assert.False(SeguridadHelper.VerifyPassword("claveIncorrecta", legacyAdminHash, out bool rehashBadLegacy));
            Assert.False(rehashBadLegacy);

            Assert.False(SeguridadHelper.VerifyPassword("admin123", string.Empty, out bool r1));
            Assert.False(r1);
            Assert.False(SeguridadHelper.VerifyPassword(string.Empty, hash1, out bool r2));
            Assert.False(r2);
            Assert.False(SeguridadHelper.VerifyPassword("admin123", "PBKDF2$notanint$abc$def", out bool r3));
            Assert.False(r3);
            Assert.False(SeguridadHelper.VerifyPassword("admin123", "PBKDF2$100000$***$***", out bool r4));
            Assert.False(r4);
            Assert.False(SeguridadHelper.VerifyPassword("admin123", "ZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZ", out bool r5));
            Assert.False(r5);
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
        public void CalculadoraTarifas_LimitesSemanaSanta_YGuardPorcentajeIva()
        {
            // 2027 Easter Sunday is March 28 -> Palm Sunday is March 21
            var antesRamos = CalculadoraTarifas.Calcular(new(2027, 3, 18), new(2027, 3, 19), 100m, 2, 2, false, 0.16m);
            Assert.Equal(0m, antesRamos.RecargoTemporada);

            var domingoRamos = CalculadoraTarifas.Calcular(new(2027, 3, 21), new(2027, 3, 22), 100m, 2, 2, false, 0.16m);
            Assert.Equal(25m, domingoRamos.RecargoTemporada);

            var domingoPascua = CalculadoraTarifas.Calcular(new(2027, 3, 28), new(2027, 3, 29), 100m, 2, 2, false, 0.16m);
            Assert.Equal(25m, domingoPascua.RecargoTemporada);

            var lunesPostPascua = CalculadoraTarifas.Calcular(new(2027, 3, 29), new(2027, 3, 30), 100m, 2, 2, false, 0.16m);
            Assert.Equal(0m, lunesPostPascua.RecargoTemporada);

            // 2026 Easter Sunday is April 5 -> April 14 (Tue) is NOT Semana Santa anymore (old hardcoded Apr 1-15 bug fixed)
            var abril14En2026 = CalculadoraTarifas.Calcular(new(2026, 4, 14), new(2026, 4, 15), 100m, 2, 2, false, 0.16m);
            Assert.Equal(0m, abril14En2026.RecargoTemporada);

            Assert.Throws<ArgumentOutOfRangeException>(() =>
                CalculadoraTarifas.Calcular(new(2026, 6, 10), new(2026, 6, 11), 100m, 2, 2, false, -0.01m));
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                CalculadoraTarifas.Calcular(new(2026, 6, 10), new(2026, 6, 11), 100m, 2, 2, false, 0.31m));

            var ivaCero = CalculadoraTarifas.Calcular(new(2026, 6, 10), new(2026, 6, 11), 100m, 2, 2, false, 0.00m);
            Assert.Equal(0m, ivaCero.Impuestos);

            var ivaTreinta = CalculadoraTarifas.Calcular(new(2026, 6, 10), new(2026, 6, 11), 100m, 2, 2, false, 0.30m);
            Assert.Equal(30m, ivaTreinta.Impuestos);
        }

        [Fact]
        public void OpcionesHotel_ValoresPorDefecto_CoincidenConEspecificacion()
        {
            var opciones = new OpcionesHotel();
            Assert.Equal("Central America Standard Time", opciones.TimeZoneId);
            Assert.Equal(0.13m, opciones.PorcentajeIva);
            Assert.Equal(new TimeOnly(6, 0), opciones.HoraAperturaRestaurante);
            Assert.Equal(new TimeOnly(23, 0), opciones.HoraCierreRestaurante);
            Assert.Equal(15, opciones.MinutosLimiteModificacionPedido);
        }

        [Fact]
        public void RelojFalsoYRelojHotel_ConviertenZonaHorariaCostaRicaCorrectamente()
        {
            // 2026-06-16 03:30 UTC == 2026-06-15 21:30 Costa Rica (UTC-6)
            var utc = new DateTime(2026, 6, 16, 3, 30, 0, DateTimeKind.Utc);
            IRelojHotel relojFalso = new RelojFalso(utc);

            Assert.Equal(utc, relojFalso.UtcNow);
            Assert.Equal(new DateTime(2026, 6, 15, 21, 30, 0), relojFalso.LocalNow);
            Assert.Equal(new DateOnly(2026, 6, 15), relojFalso.HoyHotel);
            Assert.Equal(new DateOnly(2026, 6, 15), relojFalso.ConvertirUtcAFechaHotel(utc));
            Assert.Equal(new TimeOnly(21, 30), relojFalso.ConvertirUtcAHoraHotel(utc));
            Assert.Equal(utc, relojFalso.ConvertirLocalAUtc(new DateTime(2026, 6, 15, 21, 30, 0)));

            var (inicioUtc, finExclusivoUtc) = relojFalso.RangoLocalAUtc(new DateOnly(2026, 6, 15), new DateOnly(2026, 6, 15));
            Assert.Equal(new DateTime(2026, 6, 15, 6, 0, 0, DateTimeKind.Utc), inicioUtc);
            Assert.Equal(new DateTime(2026, 6, 16, 6, 0, 0, DateTimeKind.Utc), finExclusivoUtc);

            var localSistema = new DateTime(2026, 6, 15, 14, 0, 0, DateTimeKind.Local);
            DateTime localFalsoConvertido = relojFalso.ConvertirLocalAUtc(localSistema);
            Assert.Equal(DateTimeKind.Utc, localFalsoConvertido.Kind);
            Assert.Equal(localSistema.ToUniversalTime(), localFalsoConvertido);

            Assert.Throws<ArgumentException>(() =>
                relojFalso.RangoLocalAUtc(new DateOnly(2026, 6, 16), new DateOnly(2026, 6, 15)));

            // RelojHotel con zona horaria inválida hace fallback seguro sin lanzar excepción
            IRelojHotel relojFallback = new RelojHotel(new OpcionesHotel { TimeZoneId = "Zona/Inexistente_XYZ" });
            Assert.Equal(DateTimeKind.Utc, relojFallback.UtcNow.Kind);
            Assert.Equal(DateOnly.FromDateTime(relojFallback.LocalNow), relojFallback.HoyHotel);
        }

        [Theory]
        [InlineData("Central America Standard Time")]
        [InlineData("America/Costa_Rica")]
        public void RelojHotel_Produccion_ConvierteUtcLocalYRangoEnZonaCostaRica(string timeZoneId)
        {
            IRelojHotel reloj = new RelojHotel(new OpcionesHotel { TimeZoneId = timeZoneId });

            // 2026-06-16 03:30 UTC == 2026-06-15 21:30 Costa Rica (UTC-6)
            var utc = new DateTime(2026, 6, 16, 3, 30, 0, DateTimeKind.Utc);
            var utcSinTipo = new DateTime(2026, 6, 16, 3, 30, 0, DateTimeKind.Unspecified);

            Assert.Equal(new DateOnly(2026, 6, 15), reloj.ConvertirUtcAFechaHotel(utc));
            Assert.Equal(new TimeOnly(21, 30), reloj.ConvertirUtcAHoraHotel(utc));
            Assert.Equal(new DateOnly(2026, 6, 15), reloj.ConvertirUtcAFechaHotel(utcSinTipo));
            Assert.Equal(new TimeOnly(21, 30), reloj.ConvertirUtcAHoraHotel(utcSinTipo));

            // ConvertirLocalAUtc: Unspecified (hora de pared del hotel) -> UTC
            var paredHotel = new DateTime(2026, 6, 15, 21, 30, 0, DateTimeKind.Unspecified);
            DateTime desdePared = reloj.ConvertirLocalAUtc(paredHotel);
            Assert.Equal(DateTimeKind.Utc, desdePared.Kind);
            Assert.Equal(utc, desdePared);

            // ConvertirLocalAUtc: Utc -> mismo instante UTC sin doble conversión
            DateTime desdeUtc = reloj.ConvertirLocalAUtc(utc);
            Assert.Equal(DateTimeKind.Utc, desdeUtc.Kind);
            Assert.Equal(utc, desdeUtc);

            // ConvertirLocalAUtc: Local del sistema -> ToUniversalTime() incondicional
            var localSistema = new DateTime(2026, 6, 15, 14, 0, 0, DateTimeKind.Local);
            DateTime desdeLocal = reloj.ConvertirLocalAUtc(localSistema);
            Assert.Equal(DateTimeKind.Utc, desdeLocal.Kind);
            Assert.Equal(localSistema.ToUniversalTime(), desdeLocal);

            // RangoLocalAUtc en límite de medianoche UTC
            var (inicioUtc, finExclusivoUtc) = reloj.RangoLocalAUtc(new DateOnly(2026, 6, 15), new DateOnly(2026, 6, 15));
            Assert.Equal(DateTimeKind.Utc, inicioUtc.Kind);
            Assert.Equal(DateTimeKind.Utc, finExclusivoUtc.Kind);
            Assert.Equal(new DateTime(2026, 6, 15, 6, 0, 0, DateTimeKind.Utc), inicioUtc);
            Assert.Equal(new DateTime(2026, 6, 16, 6, 0, 0, DateTimeKind.Utc), finExclusivoUtc);
            Assert.True(utc >= inicioUtc && utc < finExclusivoUtc);

            Assert.Throws<ArgumentException>(() =>
                reloj.RangoLocalAUtc(new DateOnly(2026, 6, 16), new DateOnly(2026, 6, 15)));
        }

        [Fact]
        public void RelojHotel_ConvertirLocalAUtc_ConDateTimeKindLocalNoDuplicaDesfaseCuandoZonaHotelDifiereDelHost()
        {
            // Usar una zona distinta a la del host (UTC vs UTC-6 o viceversa) para verificar conversión incondicional de DateTimeKind.Local
            string zonaDistintaAlHost = TimeZoneInfo.Local.BaseUtcOffset == TimeSpan.Zero
                ? "Central America Standard Time"
                : TimeZoneInfo.Utc.Id;
            IRelojHotel reloj = new RelojHotel(new OpcionesHotel { TimeZoneId = zonaDistintaAlHost });

            var localSistema = new DateTime(2026, 6, 15, 14, 0, 0, DateTimeKind.Local);
            DateTime convertido = reloj.ConvertirLocalAUtc(localSistema);

            Assert.Equal(DateTimeKind.Utc, convertido.Kind);
            Assert.Equal(localSistema.ToUniversalTime(), convertido);
        }

        [Fact]
        public void HotelDominio_NoReferenciaAutoMapper()
        {
            var refs = typeof(RangoFechas).Assembly.GetReferencedAssemblies();
            Assert.DoesNotContain(refs, a => a.Name == "AutoMapper");
            Assert.Equal("Hotel.LogicaNegocio", typeof(AutoMapperProfile).Assembly.GetName().Name);
        }
    }
}
