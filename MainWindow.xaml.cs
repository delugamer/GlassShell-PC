using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace LiquidDock
{
    public partial class MainWindow : Window
    {
        // APIs de Windows para controlar la barra de tareas
        [DllImport("user32.dll")]
        private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll")]
        private static extern int ShowWindow(IntPtr hwnd, int nCmdShow);

        private const int SW_HIDE = 0;
        private const int SW_SHOW = 5;

        public MainWindow()
        {
            InitializeComponent();
            PosicionarAbajo();
            OcultarBarraWindows();
            IniciarReloj();

            // Atajo de seguridad: Ctrl + Shift + Q para restaurar y salir
            this.KeyDown += (s, e) => {
                if (e.Key == Key.Q && Keyboard.Modifiers == (ModifierKeys.Control | ModifierKeys.Shift))
                    RestaurarYSalir();
            };
        }

        private void PosicionarAbajo()
        {
            var pantalla = SystemParameters.PrimaryScreenWidth;
            var alto = SystemParameters.PrimaryScreenHeight;
            this.Left = (pantalla - this.Width) / 2;
            this.Top = alto - this.Height - 10;
        }

        private void OcultarBarraWindows()
        {
            IntPtr taskbar = FindWindow("Shell_TrayWnd", "");
            if (taskbar != IntPtr.Zero) ShowWindow(taskbar, SW_HIDE);
        }

        private void MostrarBarraWindows()
        {
            IntPtr taskbar = FindWindow("Shell_TrayWnd", "");
            if (taskbar != IntPtr.Zero) ShowWindow(taskbar, SW_SHOW);
        }

        private void IniciarReloj()
        {
            DispatcherTimer timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            timer.Tick += (s, e) => TxtHora.Text = DateTime.Now.ToString("hh:mm tt");
            timer.Start();
            TxtHora.Text = DateTime.Now.ToString("hh:mm tt");
        }

        private void AbrirApp_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string comando)
            {
                try
                {
                    Process.Start(new ProcessStartInfo(comando) { UseShellExecute = true });
                }
                catch
                {
                    MessageBox.Show($"No se pudo abrir: {comando}. Puedes cambiar su ruta en Ajustes.");
                }
            }
        }

        private void AbrirAjustes_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Aquí abriremos el panel para agregar tus propias rutas .exe, cambiar transparencia y elegir widgets.", "Configuración Liquid Glass");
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
