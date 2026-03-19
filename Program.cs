using Assignment10._3.Data;
using Microsoft.EntityFrameworkCore;

namespace Assignment10._3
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

            Records.context = new CarContext();

            Records.context.Database.EnsureCreated(); // creates the car db
            Records.context.Cars.Load();


            Application.Run(new Form1());
        }
    }
}