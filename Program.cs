using Assignment_10._3.Data;

namespace Assignment_10._3
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Records.context = new CarsContext();
            Records.context.Database.EnsureCreated();
            Records.context.Makes.ToList();
            Records.context.Cars.ToList();
            Application.Run(new Form1());
        }

    }
}