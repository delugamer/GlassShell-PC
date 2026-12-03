using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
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
                Tag = rutaEjecutable,
                Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(42, 255, 255, 255)),
                BorderBrush = new SolidColorBrush(System.Windows.Media.Color.FromArgb(110, 255, 255, 255)),
                BorderThickness = new Thickness(1),
                Foreground = System.Windows.Media.Brushes.White,
                Padding = new Thickness(10, 6, 10, 6),
                Margin = new Thickness(0, 0, 8, 0),
                Cursor = Cursors.Hand,
                ToolTip = $"Abrir {nombre} ({rutaEjecutable})"
            };

            StackPanel contenido = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                VerticalAlignment = VerticalAlignment.Center
            };

            ImageSource? icono = ObtenerIconoEjecutable(rutaEjecutable);
            if (icono != null)
            {
                System.Windows.Controls.Image img = new System.Windows.Controls.Image
                {
                    Source = icono,
                    Width = 20,
                    Height = 20,
                    Margin = new Thickness(0, 0, 7, 0)
                };
                contenido.Children.Add(img);
            }

            TextBlock txt = new TextBlock
            {
                Text = nombre,
                FontSize = 12.5,
                FontWeight = FontWeights.SemiBold,
                VerticalAlignment = VerticalAlignment.Center
            };
            contenido.Children.Add(txt);

            itemBtn.Content = contenido;
            itemBtn.Click += (_, _) => EjecutarProceso(rutaEjecutable);

            TaskbarAppsPanel.Children.Add(itemBtn);
        }

        private ImageSource? ObtenerIconoEjecutable(string ruta)
        {
            try
            {
                string rutaResuelta = ResolverRutaEjecutable(ruta);
                if (!File.Exists(rutaResuelta)) return null;

                using Icon? extracted = System.Drawing.Icon.ExtractAssociatedIcon(rutaResuelta);
                if (extracted == null) return null;

                return Imaging.CreateBitmapSourceFromHIcon(
                    extracted.Handle,
                    Int32Rect.Empty,
                    BitmapSizeOptions.FromEmptyOptions());
            }
            catch
            {
                return null;
            }
        }

        private string ResolverRutaEjecutable(string comando)
        {
            if (File.Exists(comando)) return comando;

            string system32 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "System32", comando);
            if (File.Exists(system32)) return system32;

            return comando;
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
