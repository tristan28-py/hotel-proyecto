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
            // Configurar cultura de Costa Rica con formato uniforme en colones (₡)
            var cultura = (CultureInfo)new CultureInfo("es-CR").Clone();
            cultura.NumberFormat.CurrencySymbol = "₡";
            cultura.NumberFormat.CurrencyDecimalSeparator = ".";
            cultura.NumberFormat.CurrencyGroupSeparator = ",";
            cultura.NumberFormat.CurrencyPositivePattern = 0;
            cultura.NumberFormat.CurrencyNegativePattern = 1;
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
