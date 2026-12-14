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
    private const string GraphBase = "https://graph.microsoft.com/v1.0/";
    private static readonly string[] SignInScopes = { "User.Read" };
    private static readonly string[] OrgScopes = { "Organization.Read.All" };
    private static readonly string[] UserScopes = { "User.Read.All" };
    private static readonly string[] HealthScopes = { "ServiceHealth.Read.All" };
    private static readonly string[] SiteScopes = { "Sites.Read.All" };
    private static readonly string[] AuditScopes = { "AuditLog.Read.All" };

    private IPublicClientApplication? _pca;
    private AuthenticationResult? _auth;
    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(60) };
    private string _clientId = "10ca6e98-0a8e-4028-b5f2-29acb4674286";

    public MainWindow()
    {
        InitializeComponent();
        AttachNavigationHandlers(this);
        ClientIdBox.Text = LoadClientId();
        SetStatus("NO CONECTADO", "#7ED6A5");
        ShowText("Bienvenido. Conecta con Microsoft 365 para consultar datos reales del tenant SCA.");
    }


    private void AttachNavigationHandlers(DependencyObject parent)
    {
        foreach (object child in LogicalTreeHelper.GetChildren(parent))
        {
            if (child is Button navButton && navButton.Tag is string)
                navButton.Click += Navigate_Click;
            else if (child is DependencyObject dependency)
                AttachNavigationHandlers(dependency);
        }
    }

    private string LoadClientId()
    {
        try
        {
            var path = ConfigPath();
            if (File.Exists(path))
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(path));
                if (doc.RootElement.TryGetProperty("clientId", out var value))
                    return value.GetString() ?? _clientId;
            }
        }
        catch { }
        return _clientId;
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
            MessageBox.Show("Introduce un Application (client) ID válido.", "Configuración", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        File.WriteAllText(ConfigPath(), JsonSerializer.Serialize(new { clientId = _clientId }));
        ShowText("Configuración guardada.\nTenant fijado: " + TenantId + "\nClient ID: " + _clientId);
    }

    private async void Connect_Click(object sender, RoutedEventArgs e)
    {
        ConnectButton.IsEnabled = false;
        try
        {
            _clientId = ClientIdBox.Text.Trim();
            if (!Guid.TryParse(_clientId, out _))
                throw new InvalidOperationException("El Client ID no tiene un formato GUID válido.");

            File.WriteAllText(ConfigPath(), JsonSerializer.Serialize(new { clientId = _clientId }));
            SetStatus("AUTENTICANDO…", "#FFB454");
            ShowText("Abriendo autenticación de Microsoft Entra ID…");

            _pca = PublicClientApplicationBuilder.Create(_clientId)
                .WithAuthority("https://login.microsoftonline.com/" + TenantId)
                .WithDefaultRedirectUri()
                .Build();

            _auth = await _pca.AcquireTokenInteractive(SignInScopes)
                .WithPrompt(Prompt.SelectAccount)
                .WithUseEmbeddedWebView(false)
                .WithParentActivityOrWindow(new WindowInteropHelper(this).Handle)
                .ExecuteAsync();

            EnsureScaTenant(_auth);
            SetStatus("CONECTADO · SCA", "#7ED6A5");
            await LoadOverviewAsync();
        }
        catch (Exception ex)
        {
            SetStatus("ERROR DE CONEXIÓN", "#FF7777");
            ShowText("NO SE PUDO COMPLETAR LA CONEXIÓN\n\n" + ex.Message);
        }
        finally { ConnectButton.IsEnabled = true; }
    }

    private static void EnsureScaTenant(AuthenticationResult token)
    {
        if (!string.Equals(token.TenantId, TenantId, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("La cuenta autenticada pertenece a otro tenant. Consulta bloqueada por seguridad.");
    }

    private async Task<string> GraphGetAsync(string path, string[] scopes)
    {
        if (_pca is null || _auth is null)
            throw new InvalidOperationException("No existe una sesión autenticada. Pulsa primero Conectar con Microsoft 365.");

        AuthenticationResult token;
        try
        {
            token = await _pca.AcquireTokenSilent(scopes, _auth.Account).ExecuteAsync();
        }
        catch (MsalUiRequiredException)
        {
            token = await _pca.AcquireTokenInteractive(scopes)
                .WithPrompt(Prompt.SelectAccount)
                .WithUseEmbeddedWebView(false)
                .WithParentActivityOrWindow(new WindowInteropHelper(this).Handle)
                .ExecuteAsync();
            EnsureScaTenant(token);
            _auth = token;
        }

        using var request = new HttpRequestMessage(HttpMethod.Get, GraphBase + path);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token.AccessToken);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        using var response = await _http.SendAsync(request);
        var body = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            string code = "no disponible";
            string message = body;
            string requestId = response.Headers.TryGetValues("request-id", out var ids) ? ids.FirstOrDefault() ?? "no disponible" : "no disponible";
            try
            {
                using var errorDoc = JsonDocument.Parse(body);
                if (errorDoc.RootElement.TryGetProperty("error", out var error))
                {
                    if (error.TryGetProperty("code", out var c)) code = c.GetString() ?? code;
                    if (error.TryGetProperty("message", out var m)) message = m.GetString() ?? message;
                }
            }
            catch { }
            throw new HttpRequestException($"Microsoft Graph HTTP {(int)response.StatusCode} ({response.ReasonPhrase})\nCódigo: {code}\nMensaje: {message}\nRequest-id: {requestId}");
        }

        return body;
    }

    private async Task LoadOverviewAsync()
    {
        SetStatus("VALIDANDO GRAPH…", "#FFB454");
        var meJson = await GraphGetAsync("me?$select=displayName,userPrincipalName", SignInScopes);
        var orgJson = await GraphGetAsync("organization?$select=displayName,id", OrgScopes);

        using var me = JsonDocument.Parse(meJson);
        using var org = JsonDocument.Parse(orgJson);
        var user = me.RootElement;
        var organization = org.RootElement.GetProperty("value")[0];

        ShowText("CONEXIÓN Y MICROSOFT GRAPH VERIFICADOS\n\nTenant: " + organization.GetProperty("displayName").GetString() +
            "\nTenant ID: " + TenantId +
            "\nAdministrador: " + user.GetProperty("displayName").GetString() +
            "\nCuenta: " + user.GetProperty("userPrincipalName").GetString() +
            "\n\nGraph responde correctamente. Selecciona un módulo para consultar sus datos.");
        TenantHealthValue.Text = "Conectado";
        LastCollectionValue.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        SetStatus("CONECTADO · SCA", "#7ED6A5");
    }

    private async void Navigate_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.Tag is not string module) return;
        if (_auth is null)
        {
            ShowText("No hay sesión activa. Pulsa Conectar con Microsoft 365.");
            return;
        }

        try
        {
            SetStatus("CONSULTANDO: " + module.ToUpperInvariant(), "#FFB454");
            LastCollectionValue.Text = "En curso…";
            ShowText("BOTÓN ACTIVADO: " + module + "\n\nEjecutando consulta real contra Microsoft Graph…\nHora de inicio: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
            switch (module)
            {
                case "Overview":
                    await LoadOverviewAsync();
                    break;
                case "Salud del tenant":
                    ShowJson("SALUD DE SERVICIOS MICROSOFT 365", await GraphGetAsync("admin/serviceAnnouncement/healthOverviews", HealthScopes));
                    break;
                case "Identidad y seguridad":
                    ShowJson("USUARIOS DE ENTRA ID (primeros 50)", await GraphGetAsync("users?$select=id,displayName,userPrincipalName,accountEnabled&$top=50", UserScopes));
                    break;
                case "Exchange Online":
                    ShowText("EXCHANGE ONLINE\n\nEste módulo todavía no consulta buzones individuales. Requiere integrar Exchange Online PowerShell o endpoints de informes específicos. No se muestran datos simulados.");
                    break;
                case "SharePoint y OneDrive":
                    ShowJson("SITIOS SHAREPOINT (hasta 50)", await GraphGetAsync("sites?search=*&$top=50", SiteScopes));
                    break;
                case "Microsoft Teams":
                    ShowText("MICROSOFT TEAMS\n\nLa consulta de calidad de llamadas aún no está implementada. Requiere CallRecords.Read.All y un endpoint adicional. No se muestran datos simulados.");
                    break;
                case "Licencias":
                    ShowJson("LICENCIAS Y SKU DEL TENANT", await GraphGetAsync("subscribedSkus", OrgScopes));
                    break;
                case "Auditoría y cambios":
                    ShowJson("AUDITORÍA DE DIRECTORIO (últimos 25)", await GraphGetAsync("auditLogs/directoryAudits?$top=25", AuditScopes));
                    break;
                case "Automatizaciones":
                    ShowText("AUTOMATIZACIONES\n\nLa ejecución programada y las acciones correctivas todavía no están implementadas. Esta versión no realiza cambios en el tenant.");
                    break;
                case "Configuración":
                    ShowText("CONFIGURACIÓN\n\nTenant: " + TenantId + "\nClient ID: " + _clientId +
                        "\nPermisos delegados utilizados: User.Read, Organization.Read.All, User.Read.All, ServiceHealth.Read.All, Sites.Read.All, AuditLog.Read.All" +
                        "\n\nConfiguración local: " + ConfigPath());
                    break;
                default:
                    ShowText("Módulo no reconocido: " + module);
                    break;
            }
            LastCollectionValue.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            if (_auth is not null) SetStatus("CONECTADO · SCA", "#7ED6A5");
        }
        catch (Exception ex)
        {
            LastCollectionValue.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            SetStatus("ERROR EN: " + module.ToUpperInvariant(), "#FF7777");
            ShowText("ERROR EN " + module.ToUpperInvariant() + "\n\n" + ex.Message +
                "\n\nComprueba el permiso delegado, el consentimiento administrativo y el rol requerido por Microsoft Graph.");
        }
    }

    private void ShowJson(string title, string json)
    {
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        var pretty = JsonSerializer.Serialize(root, new JsonSerializerOptions { WriteIndented = true });
        var count = root.ValueKind == JsonValueKind.Object &&
                    root.TryGetProperty("value", out var value) &&
                    value.ValueKind == JsonValueKind.Array ? value.GetArrayLength() : 1;
        LastCollectionValue.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        ShowText(title + "\nElementos devueltos: " + count + "\nHora: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + "\n\n" + pretty);
    }

    private void ShowText(string value) => OutputBox.Text = value;

    private void SetStatus(string text, string color)
    {
        ConnectionStatus.Text = "●  " + text;
        ConnectionStatus.Foreground = new System.Windows.Media.SolidColorBrush(
            (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(color));
    }
}