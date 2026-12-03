using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace LiquidDock
{
    public partial class MainWindow : Window
    {
        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr FindWindow(string lpClassName, string? lpWindowName);

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        private const int SW_HIDE = 0;
        private const int SW_SHOW = 5;
        private bool barraOculta = false;

        public MainWindow()
        {
            InitializeComponent();
            IniciarReloj();

            KeyDown += (_, e) =>
            {
                if (e.Key == Key.Q && Keyboard.Modifiers == (ModifierKeys.Control | ModifierKeys.Shift))
                {
                    RestaurarYSalir();
                }
            };
        }

        private void Continuar_Click(object sender, RoutedEventArgs e)
        {
            PanelAviso.Visibility = Visibility.Collapsed;
            PanelMenuCompleto.Visibility = Visibility.Visible;

            DoubleAnimation animacionEntrada = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(350));
            PanelMenuCompleto.BeginAnimation(OpacityProperty, animacionEntrada);

            OcultarBarraWindows();
        }

        private void AlternarBarra_Click(object sender, RoutedEventArgs e)
        {
            if (barraOculta)
                MostrarBarraWindows();
            else
                OcultarBarraWindows();
        }

        private void OcultarBarraWindows()
        {
            IntPtr mainTaskbar = FindWindow("Shell_TrayWnd", null);
            IntPtr secondaryTaskbar = FindWindow("Shell_SecondaryTrayWnd", null);

            if (mainTaskbar != IntPtr.Zero) ShowWindow(mainTaskbar, SW_HIDE);
            if (secondaryTaskbar != IntPtr.Zero) ShowWindow(secondaryTaskbar, SW_HIDE);

            barraOculta = true;
            TxtBarraEstado.Text = "Barra Windows: Oculta";
        }

        private void MostrarBarraWindows()
        {
            IntPtr mainTaskbar = FindWindow("Shell_TrayWnd", null);
            IntPtr secondaryTaskbar = FindWindow("Shell_SecondaryTrayWnd", null);

            if (mainTaskbar != IntPtr.Zero) ShowWindow(mainTaskbar, SW_SHOW);
            if (secondaryTaskbar != IntPtr.Zero) ShowWindow(secondaryTaskbar, SW_SHOW);

            barraOculta = false;
            TxtBarraEstado.Text = "Barra Windows: Visible";
        }

        private void IniciarReloj()
        {
            DispatcherTimer timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            timer.Tick += (_, _) => ActualizarReloj();
            timer.Start();
            ActualizarReloj();
        }

        private void ActualizarReloj()
        {
            TxtReloj.Text = DateTime.Now.ToString("HH:mm:ss");
            TxtFechaCompleta.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy");
        }

        private void LanzarApp_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string comando)
            {
                EjecutarProceso(comando);
            }
        }

        private void EjecutarRuta_Click(object sender, RoutedEventArgs e)
        {
            string ruta = TxtRutaPrograma.Text.Trim();
            if (!string.IsNullOrWhiteSpace(ruta))
            {
                EjecutarProceso(ruta);
            }
        }

        private void EjecutarProceso(string comando)
        {
            try
            {
                Process.Start(new ProcessStartInfo(comando) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"No se pudo abrir '{comando}':\n{ex.Message}",
                    "Error al ejecutar",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }

        private void RestaurarYSalir_Click(object sender, RoutedEventArgs e) => RestaurarYSalir();

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e) => MostrarBarraWindows();

        private void RestaurarYSalir()
        {
            MostrarBarraWindows();
            Application.Current.Shutdown();
        }
    }
}
