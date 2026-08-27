using System.Windows;
using ControlIngresos.Data;

namespace ControlIngresos.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void BtnIngresar_Click(object sender, RoutedEventArgs e)
        {
            string usuario = TxtUsuario.Text.Trim();
            string password = TxtPassword.Password;

            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(password))
            {
                TxtMensaje.Text = "Debe ingresar usuario y contraseña.";
                return;
            }

            if (Repositorio.ValidarUsuario(usuario, password))
            {
                TxtMensaje.Text = string.Empty;
                var menu = new MenuWindow();
                menu.Show();
                this.Close();
            }
            else
            {
                TxtMensaje.Text = "Usuario o contraseña incorrectos. Intente nuevamente.";
                MessageBox.Show("Usuario o contraseña incorrectos.", "Validación de acceso",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                TxtPassword.Clear();
            }
        }

        private void BtnSalir_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}
