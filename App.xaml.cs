using System;
using System.Windows;

namespace LiquidDock
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            DispatcherUnhandledException += (_, args) =>
            {
                MessageBox.Show(
                    $"Error en la interfaz:\n{args.Exception.Message}",
                    "LiquidGlass - Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                args.Handled = true;
            };

            AppDomain.CurrentDomain.UnhandledException += (_, args) =>
            {
                if (args.ExceptionObject is Exception ex)
                {
                    MessageBox.Show(
                        $"Error crítico al iniciar:\n{ex.Message}",
                        "LiquidGlass - Error Crítico",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            };

            base.OnStartup(e);
        }
    }
}
