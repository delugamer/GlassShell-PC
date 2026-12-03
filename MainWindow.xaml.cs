using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using Microsoft.Win32;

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
            CargarAppsIniciales();

            KeyDown += (_, e) =>
            {
                if (e.Key == Key.Q && Keyboard.Modifiers == (ModifierKeys.Control | ModifierKeys.Shift))
                {
                    RestaurarYSalir();
                }
            };
        }

        private void CargarAppsIniciales()
        {
            AgregarAppATaskbar("Explorador", "explorer.exe");
            AgregarAppATaskbar("Bloc de notas", "notepad.exe");
            AgregarAppATaskbar("Calculadora", "calc.exe");
        }

        private void Continuar_Click(object sender, RoutedEventArgs e)
        {
            PanelAviso.Visibility = Visibility.Collapsed;
            PanelMenuCompleto.Visibility = Visibility.Visible;

            DoubleAnimation animacionEntrada = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(320));
            PanelMenuCompleto.BeginAnimation(OpacityProperty, animacionEntrada);

            OcultarBarraWindows();
        }

        private void Encabezado_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                DragMove();
            }
        }

        private void ResizeThumb_DragDelta(object sender, DragDeltaEventArgs e)
        {
            double nuevoAncho = Width + e.HorizontalChange;
            double nuevoAlto = Height + e.VerticalChange;

            if (nuevoAncho >= MinWidth) Width = nuevoAncho;
            if (nuevoAlto >= MinHeight) Height = nuevoAlto;
        }

        private void AgregarAppArchivo_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "Selecciona una aplicación para tu taskbar Liquid Glass",
                Filter = "Programas (*.exe)|*.exe|Todos los archivos (*.*)|*.*"
            };

            if (dialog.ShowDialog() == true)
            {
                string nombre = Path.GetFileNameWithoutExtension(dialog.FileName);
                AgregarAppATaskbar(nombre, dialog.FileName);
            }
        }

        private void AgregarPreset_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string dato)
            {
                string[] partes = dato.Split('|');
                if (partes.Length == 2)
                {
                    AgregarAppATaskbar(partes[0], partes[1]);
                }
            }
        }

        private void AgregarAppATaskbar(string nombre, string rutaEjecutable)
        {
            Button itemBtn = new Button
            {
                Content = nombre,
                Tag = rutaEjecutable,
                Background = new SolidColorBrush(Color.FromArgb(42, 255, 255, 255)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(110, 255, 255, 255)),
                BorderThickness = new Thickness(1),
                Foreground = Brushes.White,
                FontSize = 12.5,
                FontWeight = FontWeights.SemiBold,
                Padding = new Thickness(14, 7, 14, 7),
                Margin = new Thickness(0, 0, 8, 0),
                Cursor = Cursors.Hand,
                ToolTip = $"Clic izquierdo: abrir {nombre} | Clic derecho: quitar de la taskbar"
            };

            // Clic izquierdo: abre la aplicación
            itemBtn.Click += (_, _) => EjecutarProceso(rutaEjecutable);

            // Clic derecho: quita el botón de la taskbar
            itemBtn.MouseRightButtonUp += (s, e) =>
            {
                e.Handled = true;
                if (s is Button clickedBtn)
                {
                    TaskbarAppsPanel.Children.Remove(clickedBtn);
                }
            };

            TaskbarAppsPanel.Children.Add(itemBtn);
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
