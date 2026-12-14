using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using Microsoft.Identity.Client;

namespace Kyndryl.M365.ProactiveAdmin360;

public partial class MainWindow : Window
{
    private const string TenantId = "cf64107d-d166-42fc-a7d6-9e68cd71674d";
    private static readonly string[] GraphScopes =
    {
        "User.Read", "Organization.Read.All", "User.Read.All",
        "ServiceHealth.Read.All", "Sites.Read.All", "Reports.Read.All",
        "AuditLog.Read.All"
    };
    private IPublicClientApplication? _pca;
    private AuthenticationResult? _auth;
    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(60) };
    private string _clientId = "10ca6e98-0a8e-4028-b5f2-29acb4674286";

    public MainWindow()
    {
        InitializeComponent();
        ClientIdBox.Text = LoadClientId();
        SetStatus("NO CONECTADO", "#7ED6A5");
        ShowText("Bienvenido. Configura el Client ID de la aplicación Entra ID de SCA y pulsa Conectar.\n\nLa aplicación está limitada al tenant SCA y utiliza permisos delegados de solo lectura.");
    }

    private string LoadClientId()
    {
        try
        {
            var path = ConfigPath();
            if (File.Exists(path))
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(path));
                return doc.RootElement.TryGetProperty("clientId", out var v) ? v.GetString() ?? "" : "";
            }
        }
        catch { }
        return "";
    }

    private static string ConfigPath()
    {
        var dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Kyndryl", "M365ProactiveAdmin360");
        Directory.CreateDirectory(dir);
        return Path.Combine(dir, "settings.json");
    }

    private void SaveSettings_Click(object sender, RoutedEventArgs e)
    {
        _clientId = ClientIdBox.Text.Trim();
        if (!Guid.TryParse(_clientId, out _))
        {
            MessageBox.Show("Introduce un Application (client) ID válido de Entra ID.", "Configuración", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        File.WriteAllText(ConfigPath(), JsonSerializer.Serialize(new { clientId = _clientId }));
        ShowText("Configuración guardada localmente. Tenant fijado: " + TenantId + "\nClient ID: " + _clientId + "\nNo se guardan contraseñas ni tokens.");
    }

    private async void Connect_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            _clientId = ClientIdBox.Text.Trim();
            if (!Guid.TryParse(_clientId, out _))
            {
                MessageBox.Show("Primero introduce un Application (client) ID válido en Configuración.", "Falta configuración", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            File.WriteAllText(ConfigPath(), JsonSerializer.Serialize(new { clientId = _clientId }));
            ConnectButton.IsEnabled = false;
            SetStatus("AUTENTICANDO…", "#FFB454");
            _pca = PublicClientApplicationBuilder.Create(_clientId)
                .WithAuthority("https://login.microsoftonline.com/" + TenantId)
                .WithDefaultRedirectUri()
                .Build();

            _auth = await _pca.AcquireTokenInteractive(SignInScopes)
                .WithPrompt(Prompt.SelectAccount)
                .WithUseEmbeddedWebView(false)
                .WithParentActivityOrWindow(new WindowInteropHelper(this).Handle)
                .ExecuteAsync();

            if (!string.Equals(_auth.TenantId, TenantId, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("La cuenta autenticada pertenece a otro tenant. Se ha bloqueado la sesión por seguridad.");

            SetStatus("CONECTADO · SCA", "#7ED6A5");
            await LoadOverviewAsync();
        }
        catch (MsalException ex)
        {
            SetStatus("ERROR DE AUTENTICACIÓN", "#FF7777");
            ShowText("No se pudo iniciar sesión.\n" + ex.Message + "\n\nComprueba el registro de aplicación, el redirect URI http://localhost y el consentimiento de permisos delegados.");
        }
        catch (Exception ex)
        {
            SetStatus("ERROR", "#FF7777");
            ShowText(ex.Message);
        }
        finally { ConnectButton.IsEnabled = true; }
    }

    private async Task<string> GraphGetAsync(string path)
    {
        if (_pca is null) throw new InvalidOperationException("Primero debes conectar con Microsoft 365.");
        var result = await _pca.AcquireTokenSilent(GraphScopes, _auth!.Account).ExecuteAsync();
        using var request = new HttpRequestMessage(HttpMethod.Get, "https://graph.microsoft.com/v1.0/" + path);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", result.AccessToken);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        using var response = await _http.SendAsync(request);
        var body = await response.Content.ReadAsStringAsync();
        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException($"Microsoft Graph devolvió {(int)response.StatusCode} ({response.ReasonPhrase}).\n{body}");
        return body;
    }

    private async Task LoadOverviewAsync()
    {
        var meTask = GraphGetAsync("me?$select=displayName,userPrincipalName", SignInScopes);
        var orgTask = GraphGetAsync("organization?$select=displayName,id,verifiedDomains", OrgScopes);
        await Task.WhenAll(meTask, orgTask);
        using var me = JsonDocument.Parse(await meTask);
        using var org = JsonDocument.Parse(await orgTask);
        var user = me.RootElement;
        var organization = org.RootElement.GetProperty("value")[0];
        ShowText("CONEXIÓN CORRECTA\n\nTenant: " + organization.GetProperty("displayName").GetString() +
            "\nTenant ID: " + TenantId +
            "\nAdministrador conectado: " + user.GetProperty("displayName").GetString() +
            "\nCuenta: " + user.GetProperty("userPrincipalName").GetString() +
            "\n\nSelecciona un módulo del menú para consultar datos reales de Microsoft Graph.");
        TenantHealthValue.Text = "Conectado";
        LastCollectionValue.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
    }

    private async void Navigate_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.Tag is not string module) return;
        if (_auth is null)
        {
            ShowText("Este módulo necesita conexión. Configura el Client ID y pulsa Conectar con Microsoft 365.");
            return;
        }

        try
        {
            SetStatus("CONSULTANDO GRAPH…", "#FFB454");\n            ShowText("Consultando " + module + " en Microsoft Graph…\\nLa consulta puede tardar unos segundos.");
            switch (module)
            {
                case "Overview": await LoadOverviewAsync(); break;
                case "Salud del tenant":
                    ShowJson("SALUD DE SERVICIOS MICROSOFT 365", await GraphGetAsync("admin/serviceAnnouncement/healthOverviews", HealthScopes));
                    break;
                case "Identidad y seguridad":
                    ShowJson("USUARIOS DE ENTRA ID (primeros 50)", await GraphGetAsync("users?$select=id,displayName,userPrincipalName,accountEnabled&$top=50", UserScopes));
                    break;
                case "Exchange Online":
                    ShowText("EXCHANGE ONLINE\n\nSe requiere Reports.Read.All y el endpoint de informes de uso. La consulta de buzones individuales no se obtiene de este módulo Graph; se integrará con Exchange Online PowerShell en una fase posterior.\n\nLa conexión Microsoft Graph está activa.");
                    break;
                case "SharePoint y OneDrive":
                    ShowJson("SITIOS SHAREPOINT (búsqueda *)", await GraphGetAsync("sites?search=*&$top=50", SiteScopes));
                    break;
                case "Microsoft Teams":
                    ShowText("MICROSOFT TEAMS\n\nLa conexión Graph está activa. Los informes de actividad de Teams requieren Reports.Read.All y pueden tardar en generarse. La consulta de calidad de llamadas requiere además CallRecords.Read.All y su consentimiento administrativo.");
                    break;
                case "Licencias":
                    ShowJson("LICENCIAS Y SKU DEL TENANT", await GraphGetAsync("subscribedSkus", OrgScopes));
                    break;
                case "Auditoría y cambios":
                    ShowJson("AUDITORÍA DE DIRECTORIO (últimos 25)", await GraphGetAsync("auditLogs/directoryAudits?$top=25", AuditScopes));
                    break;
                case "Automatizaciones":
                    ShowText("CENTRO DE AUTOMATIZACIONES\n\nLa conexión está activa. Esta versión no ejecuta cambios ni tareas programadas. Las automatizaciones se habilitarán con políticas, registro y confirmación explícita.");
                    break;
                case "Configuración":
                    ShowText("CONFIGURACIÓN\n\nTenant fijado: " + TenantId + "\nClient ID: " + _clientId + "\nPermisos delegados solicitados: " + string.Join(", ", SignInScopes.Concat(OrgScopes).Concat(UserScopes).Concat(HealthScopes).Concat(SiteScopes).Concat(ReportScopes).Concat(AuditScopes).Distinct()) + "\n\nEl Client ID se guarda en %APPDATA%\\Kyndryl\\M365ProactiveAdmin360\\settings.json. No se guardan contraseñas ni tokens.");
                    break;
            }
        }
        catch (MsalUiRequiredException)
        {
            SetStatus("CONSENTIMIENTO NECESARIO", "#FFB454");
            ShowText("Microsoft Entra ID requiere interacción o consentimiento adicional. Cierra sesión, vuelve a conectar y acepta el consentimiento solicitado. Si aparece AADSTS65001, un administrador debe conceder consentimiento a los permisos delegados de la aplicación.");
        }
        catch (Exception ex)
        {
            ShowText("ERROR EN " + module.ToUpperInvariant() + "\n\n" + ex.Message);
        }
    }

    private void ShowJson(string title, string json)
    {
        using var doc = JsonDocument.Parse(json);
        var pretty = JsonSerializer.Serialize(doc.RootElement, new JsonSerializerOptions { WriteIndented = true });
        ShowText(title + "\n\n" + pretty);
    }

    private void ShowText(string value) => OutputBox.Text = value;

    private void SetStatus(string text, string color)
    {
        ConnectionStatus.Text = "●  " + text;
        ConnectionStatus.Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(color));
    }
}