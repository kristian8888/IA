using System.Windows;
namespace Kyndryl.M365.ProactiveAdmin360;
public partial class MainWindow : Window
{
 public MainWindow() => InitializeComponent();
 private void ConfigureConnection_Click(object sender, RoutedEventArgs e)
 {
  MessageBox.Show(
   "El siguiente paso es registrar/configurar la aplicación en Microsoft Entra ID para el tenant SCA. No se almacenan credenciales ni secretos en este proyecto. La conexión se implementará con autenticación segura y permisos mínimos.",
   "Configuración de Microsoft 365", MessageBoxButton.OK, MessageBoxImage.Information);
 }
}