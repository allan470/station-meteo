namespace station_météo
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Configuration de l'application (DPI, police par défaut...) : https://aka.ms/applicationconfiguration
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}
