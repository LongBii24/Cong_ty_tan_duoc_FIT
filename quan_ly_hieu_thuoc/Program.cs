using OfficeOpenXml;
using quan_ly_hieu_thuoc.Model;
using quan_ly_hieu_thuoc.View;
using quan_ly_hieu_thuoc.Views;
using quanLyHieuThuoc.Views;

namespace quan_ly_hieu_thuoc
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ExcelPackage.LicenseContext = LicenseContext.Commercial;
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            FormLogin formLogin = new FormLogin();
            formLogin.StartPosition = FormStartPosition.CenterScreen;
            Application.Run(formLogin);
        }
    }
}
//hellooooooo