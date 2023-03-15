namespace DesktopAppMediaBazaar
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

            //EmployeeController _employeeController = new EmployeeController();
            //DBHelper _dbHelper = new DBHelper();

            //Application.Run(new AdminEmployeesForm(_employeeController, _dbHelper));
            Application.Run(new LogIn());
        }
    }
}