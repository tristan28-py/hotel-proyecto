using System.Globalization;
using Hotel.WindowsForms.Controllers;
using Hotel.WindowsForms.Views;
using Microsoft.Extensions.Configuration;

namespace Hotel.WindowsForms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Mantener fechas en español y moneda uniforme en dólares ($) en toda la aplicación
            var cultura = (CultureInfo)new CultureInfo("es-MX").Clone();
            cultura.NumberFormat.CurrencySymbol = "$";
            CultureInfo.DefaultThreadCurrentCulture = cultura;
            CultureInfo.DefaultThreadCurrentUICulture = cultura;

            ApplicationConfiguration.Initialize();

            var config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .Build();

            string apiUrl = config["ApiSettings:BaseUrl"] ?? "http://localhost:5295";
            var appContext = new HotelAppContext(apiUrl);

            Application.Run(new FrmLogin(appContext));
        }
    }
}
