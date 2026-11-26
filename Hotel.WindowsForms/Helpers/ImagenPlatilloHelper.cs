using System.Collections.Concurrent;
using System.Drawing.Drawing2D;

namespace Hotel.WindowsForms.Helpers
{
    public static class ImagenPlatilloHelper
    {
        private static readonly HttpClient Http = new()
        {
            Timeout = TimeSpan.FromSeconds(8)
        };

        private static readonly ConcurrentDictionary<string, Image> CacheArchivos = new(StringComparer.OrdinalIgnoreCase);
        private static readonly ConcurrentDictionary<string, Image> CacheCategorias = new(StringComparer.OrdinalIgnoreCase);
        private static readonly ConcurrentDictionary<string, Image> CacheSuites = new(StringComparer.OrdinalIgnoreCase);
        private static readonly ConcurrentDictionary<string, Image> CacheUrls = new(StringComparer.OrdinalIgnoreCase);

        private static string RutaAssets => Path.Combine(AppContext.BaseDirectory, "Assets");

        public static Image? ObtenerFotoHero() => CargarAssetLocal("hero_resort.jpg");

        public static Image ObtenerFotoSuite(string? tipoHabitacion, string numero, bool tieneVistaMar, bool tieneJacuzzi)
        {
            string norm = (tipoHabitacion ?? string.Empty).ToLowerInvariant();
            string archivo = norm switch
            {
                var s when s.Contains("presidencial") => "suite_presidencial.jpg",
                var s when s.Contains("ejecutiva") || s.Contains("suite") => "suite_ejecutiva.jpg",
                var s when s.Contains("familiar") => "suite_familiar.jpg",
                var s when s.Contains("doble") => "suite_doble.jpg",
                _ => "suite_simple.jpg"
            };

            return CargarAssetLocal(archivo) ?? ObtenerIlustracionSuite(tipoHabitacion, numero, tieneVistaMar, tieneJacuzzi);
        }

        public static Image ObtenerImagenPorCategoria(string? categoria)
        {
            string norm = (categoria ?? string.Empty).ToLowerInvariant();
            string archivo = norm switch
            {
                var s when s.Contains("entrada") => "cat_entradas.jpg",
                var s when s.Contains("fuerte") || s.Contains("principal") => "cat_platos_fuertes.jpg",
                var s when s.Contains("guarnic") || s.Contains("ensalad") => "cat_guarniciones.jpg",
                var s when s.Contains("postre") || s.Contains("dulce") => "cat_postres.jpg",
                var s when s.Contains("vino") || s.Contains("licor") => "cat_vinos.jpg",
                var s when s.Contains("bebida") || s.Contains("cafe") || s.Contains("jugo") => "cat_bebidas.jpg",
                _ => "cat_platos_fuertes.jpg"
            };

            var foto = CargarAssetLocal(archivo);
            if (foto != null) return foto;

            string clave = string.IsNullOrWhiteSpace(categoria) ? "Cocina" : categoria.Trim();
            return CacheCategorias.GetOrAdd(clave, CrearFallbackCategoria);
        }

        public static Image ObtenerIlustracionSuite(string? tipoHabitacion, string numero, bool tieneVistaMar, bool tieneJacuzzi)
        {
            var foto = CargarAssetLocal((tipoHabitacion ?? string.Empty).ToLowerInvariant() switch
            {
                var s when s.Contains("presidencial") => "suite_presidencial.jpg",
                var s when s.Contains("ejecutiva") || s.Contains("suite") => "suite_ejecutiva.jpg",
                var s when s.Contains("familiar") => "suite_familiar.jpg",
                var s when s.Contains("doble") => "suite_doble.jpg",
                _ => "suite_simple.jpg"
            });
            if (foto != null) return foto;

            string clave = $"{tipoHabitacion}|{numero}|{tieneVistaMar}|{tieneJacuzzi}";
            return CacheSuites.GetOrAdd(clave, _ => CrearFallbackSuite(numero));
        }

        public static async Task CargarImagenEnPictureBoxAsync(PictureBox pic, string? imagenUrl, string? categoria)
        {
            Image fallback = ObtenerImagenPorCategoria(categoria);
            if (!pic.IsDisposed)
                pic.Image = fallback;

            if (string.IsNullOrWhiteSpace(imagenUrl))
                return;

            string url = imagenUrl.Trim();
            if (CacheUrls.TryGetValue(url, out var cached))
            {
                if (!pic.IsDisposed)
                    pic.Image = cached;
                return;
            }

            try
            {
                Image? cargada = null;

                if (Uri.TryCreate(url, UriKind.Absolute, out var uri) &&
                    (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
                {
                    byte[] bytes = await Http.GetByteArrayAsync(uri);
                    using var ms = new MemoryStream(bytes);
                    using var temp = Image.FromStream(ms);
                    cargada = new Bitmap(temp);
                }
                else if (File.Exists(url))
                {
                    byte[] bytes = await File.ReadAllBytesAsync(url);
                    using var ms = new MemoryStream(bytes);
                    using var temp = Image.FromStream(ms);
                    cargada = new Bitmap(temp);
                }

                if (cargada != null)
                {
                    CacheUrls.TryAdd(url, cargada);
                    if (!pic.IsDisposed && pic.IsHandleCreated)
                    {
                        pic.BeginInvoke(() =>
                        {
                            if (!pic.IsDisposed)
                                pic.Image = cargada;
                        });
                    }
                    else if (!pic.IsDisposed)
                    {
                        pic.Image = cargada;
                    }
                }
            }
            catch
            {
                // Mantener fotografía por categoría si falla la URL externa
            }
        }

        public static async Task<Image> CargarImagenRemotaOCategoriaAsync(string? imagenUrl, string? categoria)
        {
            Image fallback = ObtenerImagenPorCategoria(categoria);
            if (string.IsNullOrWhiteSpace(imagenUrl)) return fallback;

            string url = imagenUrl.Trim();
            if (CacheUrls.TryGetValue(url, out var cached)) return cached;

            try
            {
                if (Uri.TryCreate(url, UriKind.Absolute, out var uri) &&
                    (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
                {
                    byte[] bytes = await Http.GetByteArrayAsync(uri);
                    using var ms = new MemoryStream(bytes);
                    using var temp = Image.FromStream(ms);
                    var bmp = new Bitmap(temp);
                    CacheUrls.TryAdd(url, bmp);
                    return bmp;
                }
                if (File.Exists(url))
                {
                    byte[] bytes = await File.ReadAllBytesAsync(url);
                    using var ms = new MemoryStream(bytes);
                    using var temp = Image.FromStream(ms);
                    var bmp = new Bitmap(temp);
                    CacheUrls.TryAdd(url, bmp);
                    return bmp;
                }
            }
            catch
            {
                // Ignorar error y usar fotografía local
            }

            return fallback;
        }

        private static Image? CargarAssetLocal(string nombreArchivo)
        {
            string ruta = Path.Combine(RutaAssets, nombreArchivo);
            if (!File.Exists(ruta))
            {
                // También buscar en el directorio del proyecto durante depuración si aún no se copió
                string? dir = AppContext.BaseDirectory;
                for (int i = 0; i < 4 && dir != null; i++)
                {
                    string alt = Path.Combine(dir, "Assets", nombreArchivo);
                    if (File.Exists(alt)) { ruta = alt; break; }
                    dir = Directory.GetParent(dir)?.FullName;
                }
            }

            if (!File.Exists(ruta)) return null;

            return CacheArchivos.GetOrAdd(ruta, p =>
            {
                byte[] bytes = File.ReadAllBytes(p);
                using var ms = new MemoryStream(bytes);
                using var temp = Image.FromStream(ms);
                return new Bitmap(temp);
            });
        }

        private static Image CrearFallbackCategoria(string categoria)
        {
            var bmp = new Bitmap(264, 120);
            using var g = Graphics.FromImage(bmp);
            g.Clear(UiTheme.SuperficieLino);
            using var f = new Font("Georgia", 11f);
            using var b = new SolidBrush(UiTheme.TextoSuave);
            var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString(categoria, f, b, new RectangleF(0, 0, 264, 120), sf);
            return bmp;
        }

        private static Image CrearFallbackSuite(string numero)
        {
            var bmp = new Bitmap(300, 150);
            using var g = Graphics.FromImage(bmp);
            g.Clear(UiTheme.SidebarFondo);
            using var f = new Font("Georgia", 14f);
            using var b = new SolidBrush(UiTheme.TextoSobreOscuro);
            var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString($"Habitación {numero}", f, b, new RectangleF(0, 0, 300, 150), sf);
            return bmp;
        }
    }
}
