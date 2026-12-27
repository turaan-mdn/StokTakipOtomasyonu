using System.Globalization;

namespace StokTakipOtomasyonu
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            var tr = new CultureInfo("tr-TR");
            CultureInfo.DefaultThreadCurrentCulture = tr;
            CultureInfo.DefaultThreadCurrentUICulture = tr;

            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}
