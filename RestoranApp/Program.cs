using System.Globalization;

namespace RestoranApp;

static class Program
{
    /// <summary>
    /// Uygulamanın giriş noktası.
    /// Tüm veritabanı çağrıları yalnızca stored procedure'ler üzerinden yapılır.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // Türkçe sayı / tarih biçimi (₺ tutarlarında binlik ayraç, ondalık virgül)
        var culture = new CultureInfo("tr-TR");
        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
        Thread.CurrentThread.CurrentCulture = culture;
        Thread.CurrentThread.CurrentUICulture = culture;

        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}
