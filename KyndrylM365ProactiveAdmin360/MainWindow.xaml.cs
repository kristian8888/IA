using System.IO;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows.Media;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using Microsoft.Identity.Client;

namespace Kyndryl.M365.ProactiveAdmin360;

public partial class MainWindow : Window
{
    private const string TenantId = "cf64107d-d166-42fc-a7d6-9e68cd71674d";
    private const string GraphBase = "https://graph.microsoft.com/v1.0/";
    private static readonly string[] SignInScopes = { "User.Read", "Organization.Read.All", "User.Read.All", "ServiceHealth.Read.All", "Sites.Read.All", "AuditLog.Read.All" };
    private static readonly string[] OrgScopes = { "Organization.Read.All" };
    private static readonly string[] UserScopes = { "User.Read.All" };
    private static readonly string[] HealthScopes = { "ServiceHealth.Read.All" };
    private static readonly string[] SiteScopes = { "Sites.Read.All" };
    private static readonly string[] AuditScopes = { "AuditLog.Read.All" };

    private IPublicClientApplication? _pca;
    private AuthenticationResult? _auth;
    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(60) };
    private string _clientId = "10ca6e98-0a8e-4028-b5f2-29acb4674286";
    private readonly ObservableCollection<object> _services = new();
    private readonly ObservableCollection<object> _findings = new();

    public MainWindow()
    {
        InitializeComponent();
        Loaded += MainWindow_Loaded;
        ClientIdBox.Text = LoadClientId();
        ServiceItems.ItemsSource = _services;
        FindingsItems.ItemsSource = _findings;
        SetStatus("NO CONECTADO", "#7ED6A5");
        ShowText("Bienvenido. Conecta con Microsoft 365 para consultar datos reales del tenant SCA.");
    }


    private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        Loaded -= MainWindow_Loaded;
        await Task.Delay(350);
        if (!IsVisible) return;
        await ConnectAsync();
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

    private async void Connect_Click(object sender, RoutedEventArgs e) => await ConnectAsync();

    private async Task ConnectAsync()
    {
        ConnectButton.IsEnabled = false;
        try
        {
            _clientId = ClientIdBox.Text.Trim();
            if (!Guid.TryParse(_clientId, out _))
                throw new InvalidOperationException("El Client ID no tiene un formato GUID válido.");

            File.WriteAllText(ConfigPath(), JsonSerializer.Serialize(new { clientId = _clientId }));
            SetStatus("AUTENTICANDO…", "#FFB454");
            SetActivity("Abriendo autenticación de Microsoft Entra ID…", "#FFB454");
            ShowText("Abriendo autenticación de Microsoft Entra ID…");
            LogDiagnostic("Inicio de autenticación. Client ID: " + _clientId);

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
            SetActivity("Autenticación correcta. Validando permisos y consultando el tenant…", "#7ED6A5");
            LogDiagnostic("Autenticación correcta. TenantId: " + _auth.TenantId + "; Account: " + (_auth.Account?.Username ?? "no disponible"));

            try
            {
                await LoadOverviewAsync();
                SetActivity("Conectado a SCA. Cargando salud de servicios…", "#7ED6A5");
            }
            catch (Exception ex)
            {
                LogDiagnostic("Error al consultar organización/usuario: " + ex);
                SetActivity("Autenticado, pero falló la consulta inicial: " + ex.Message, "#FF7777");
                ShowText("AUTENTICACIÓN CORRECTA, PERO FALLÓ LA CONSULTA INICIAL\n\n" + ex.Message +
                    "\n\nRevisa el permiso delegado y el consentimiento en Entra ID. La aplicación permanecerá abierta.");
                return;
            }

            await PreloadTenantDataAsync();
        }
        catch (Exception ex)
        {
            LogDiagnostic("Fallo en conexión: " + ex);
            SetStatus("ERROR DE CONEXIÓN", "#FF7777");
            SetActivity("No se pudo completar la conexión: " + ex.Message, "#FF7777");
            ShowText("NO SE PUDO COMPLETAR LA CONEXIÓN\n\n" + ex.Message +
                "\n\nLa aplicación permanecerá abierta. Registro: " + LogPath());
            MessageBox.Show(ex.Message + "\n\nConsulta el registro en:\n" + LogPath(), "Error de conexión Microsoft 365", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally { ConnectButton.IsEnabled = true; }
    }

    private async Task PreloadTenantDataAsync()
    {
        var modules = new (string Name, string Path, string[] Scopes)[]
        {
            ("Salud de servicios", "admin/serviceAnnouncement/healthOverviews", HealthScopes),
            ("Usuarios y asignaciones", "users?$select=id,displayName,userPrincipalName,mail,accountEnabled,assignedLicenses&$top=999", UserScopes),
            ("Catálogo de licencias", "subscribedSkus", OrgScopes),
            ("Sitios SharePoint", "sites?search=*&$top=200", SiteScopes),
            ("Auditoría de directorio", "auditLogs/directoryAudits?$top=100", AuditScopes)
        };

        _cachedModuleData.Clear();
        var errors = new List<string>();
        int completed = 0;
        foreach (var module in modules)
        {
            try
            {
                SetActivity("Recopilando " + module.Name + " (" + (completed + 1) + "/" + modules.Length + ")…", "#FFB454");
                string json = module.Name == "Salud de servicios"
                    ? await GraphGetAsync(module.Path, module.Scopes)
                    : await GraphGetPagedAsync(module.Path, module.Scopes, 10);
                _cachedModuleData[module.Name] = json;
                if (module.Name == "Salud de servicios") await LoadHealthDashboardAsync(json);
                completed++;
                LogDiagnostic("Precarga correcta: " + module.Name);
            }
            catch (Exception ex)
            {
                errors.Add(module.Name + ": " + ex.Message);
                _cachedModuleData[module.Name] = "CONSULTA NO DISPONIBLE: " + ex.Message;
                LogDiagnostic("Error en precarga " + module.Name + ": " + ex);
            }
        }

        BuildLicenseAssignmentSummary();
        BuildAssistantUserIndex();
        BuildCompactAssistantSummaries();
        UpdateIntelligenceMetrics();
        LastCollectionValue.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        if (errors.Count == 0)
        {
            SetActivity("Conectado a SCA · " + completed + " conjuntos de datos recopilados. El asistente ya puede responder.", "#7ED6A5");
            AddAssistantBubble("Conexión completada. Ya he recopilado automáticamente salud de servicios, usuarios, licencias, SharePoint y auditoría. Puedes preguntarme directamente por los datos disponibles.", false);
        }
        else
        {
            SetActivity("Conectado a SCA · Precarga parcial (" + completed + "/" + modules.Length + ").", "#FFB454");
            AddAssistantBubble("He terminado la recopilación parcial. Algunos datos no están disponibles por permisos o errores de Graph:\n• " + string.Join("\n• ", errors), false);
        }
    }

    private void UpdateIntelligenceMetrics()
    {
        InsightUsersValue.Text = "—";
        InsightE5Value.Text = "—";
        InsightSitesValue.Text = "—";
        InsightDisabledLicensedValue.Text = "—";
        try
        {
            if (_cachedModuleData.TryGetValue("Usuarios y asignaciones", out var usersJson))
            {
                using var usersDoc = JsonDocument.Parse(usersJson);
                var users = usersDoc.RootElement.GetProperty("value").EnumerateArray().ToArray();
                InsightUsersValue.Text = users.Length.ToString("N0");
                int disabledWithLicense = users.Count(user =>
                    user.TryGetProperty("accountEnabled", out var enabled) && enabled.ValueKind == JsonValueKind.False &&
                    user.TryGetProperty("assignedLicenses", out var assigned) && assigned.ValueKind == JsonValueKind.Array &&
                    assigned.GetArrayLength() > 0);
                InsightDisabledLicensedValue.Text = disabledWithLicense.ToString("N0");
                _cachedModuleData["Resumen de cuentas con posible desperdicio"] =
                    disabledWithLicense == 0
                    ? "No se han encontrado cuentas deshabilitadas con licencias asignadas en la muestra recuperada."
                    : "Cuentas deshabilitadas que aún tienen una o más licencias asignadas: " + disabledWithLicense.ToString("N0") +
                      ". Son candidatas a revisión; no se recomienda retirar licencias automáticamente.";

                if (_cachedModuleData.TryGetValue("Catálogo de licencias", out var skusJson))
                {
                    using var skusDoc = JsonDocument.Parse(skusJson);
                    var e5Ids = skusDoc.RootElement.GetProperty("value").EnumerateArray()
                        .Where(s => s.TryGetProperty("skuPartNumber", out var part) && (part.GetString() ?? "").Contains("E5", StringComparison.OrdinalIgnoreCase))
                        .Select(s => s.TryGetProperty("skuId", out var id) ? id.GetString() : null)
                        .Where(id => !string.IsNullOrWhiteSpace(id))
                        .ToHashSet(StringComparer.OrdinalIgnoreCase);
                    int e5Users = users.Count(user => user.TryGetProperty("assignedLicenses", out var assigned) &&
                        assigned.ValueKind == JsonValueKind.Array &&
                        assigned.EnumerateArray().Any(lic => lic.TryGetProperty("skuId", out var id) && e5Ids.Contains(id.GetString() ?? "")));
                    InsightE5Value.Text = e5Users.ToString("N0");
                }
            }
            if (_cachedModuleData.TryGetValue("Sitios SharePoint", out var sitesJson))
            {
                using var sitesDoc = JsonDocument.Parse(sitesJson);
                InsightSitesValue.Text = sitesDoc.RootElement.TryGetProperty("value", out var sites) && sites.ValueKind == JsonValueKind.Array ? sites.GetArrayLength().ToString("N0") : "0";
            }

        }
        catch (Exception ex) { LogDiagnostic("No se pudieron actualizar los indicadores de inteligencia: " + ex); }
    }

    private async Task<string> GraphGetPagedAsync(string path, string[] scopes, int maxPages)
    {
        var all = new List<JsonElement>();
        string nextPath = path;
        for (int page = 0; page < maxPages && !string.IsNullOrWhiteSpace(nextPath); page++)
        {
            string body = await GraphGetAsync(nextPath, scopes);
            using var doc = JsonDocument.Parse(body);
            if (doc.RootElement.TryGetProperty("value", out var values) && values.ValueKind == JsonValueKind.Array)
                all.AddRange(values.EnumerateArray().Select(v => v.Clone()));
            else
                all.Add(doc.RootElement.Clone());

            nextPath = doc.RootElement.TryGetProperty("@odata.nextLink", out var next)
                ? next.GetString() ?? string.Empty
                : string.Empty;
            if (!string.IsNullOrWhiteSpace(nextPath))
            {
                var marker = "/v1.0/";
                int index = nextPath.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
                nextPath = index >= 0 ? nextPath[(index + marker.Length)..] : string.Empty;
            }
        }
        return JsonSerializer.Serialize(new { value = all });
    }

    private void BuildCompactAssistantSummaries()
    {
        try
        {
            if (_cachedModuleData.TryGetValue("Resumen de licencias por usuario", out var licenses))
            {
                var lines = licenses.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                _cachedModuleData["Resumen de licencias por usuario"] = string.Join(Environment.NewLine, lines);
            }

            if (_cachedModuleData.TryGetValue("Sitios SharePoint", out var sitesJson))
            {
                using var doc = JsonDocument.Parse(sitesJson);
                int count = doc.RootElement.TryGetProperty("value", out var values) && values.ValueKind == JsonValueKind.Array ? values.GetArrayLength() : 0;
                _cachedModuleData["Resumen de SharePoint"] = "Sitios recuperados: " + count.ToString("N0") + ".";
            }

            if (_cachedModuleData.TryGetValue("Salud de servicios", out var healthJson))
            {
                using var doc = JsonDocument.Parse(healthJson);
                var issues = doc.RootElement.GetProperty("value").EnumerateArray()
                    .Select(item => new {
                        Name = item.TryGetProperty("service", out var n) ? n.GetString() ?? "Servicio" : "Servicio",
                        Status = item.TryGetProperty("status", out var st) ? st.GetString() ?? "unknown" : "unknown"
                    })
                    .Where(x => !x.Status.Equals("serviceOperational", StringComparison.OrdinalIgnoreCase) &&
                                !x.Status.Equals("serviceRestored", StringComparison.OrdinalIgnoreCase))
                    .ToArray();
                _cachedModuleData["Resumen de Service Health"] = issues.Length == 0
                    ? "No se han detectado servicios degradados en la última consulta."
                    : "Servicios con estado distinto de operativo (" + issues.Length + "):\n" +
                      string.Join("\n", issues.Select(x => "• " + x.Name + " — " + x.Status));
            }

            if (_cachedModuleData.TryGetValue("Auditoría de directorio", out var auditJson))
            {
                using var doc = JsonDocument.Parse(auditJson);
                var events = doc.RootElement.TryGetProperty("value", out var values) && values.ValueKind == JsonValueKind.Array
                    ? values.EnumerateArray().Take(8).Select(item =>
                    {
                        var activity = item.TryGetProperty("activityDisplayName", out var a) ? a.GetString() : "Actividad";
                        var when = item.TryGetProperty("activityDateTime", out var dt) ? dt.GetString() : "";
                        var actor = "Actor no disponible";
                        if (item.TryGetProperty("initiatedBy", out var by) && by.TryGetProperty("user", out var user) &&
                            user.TryGetProperty("userPrincipalName", out var upn)) actor = upn.GetString() ?? actor;
                        return "• " + when + " | " + activity + " | " + actor;
                    }).ToArray() : Array.Empty<string>();
                _cachedModuleData["Resumen de auditoría"] = events.Length == 0 ? "No hay eventos en la muestra recuperada." : string.Join("\n", events);
            }
        }
        catch (Exception ex) { LogDiagnostic("Error al crear resúmenes compactos para el asistente: " + ex); }
    }

    private void BuildLicenseAssignmentSummary()
    {
        if (!_cachedModuleData.TryGetValue("Usuarios y asignaciones", out var usersJson) ||
            !_cachedModuleData.TryGetValue("Catálogo de licencias", out var skusJson)) return;

        try
        {
            using var usersDoc = JsonDocument.Parse(usersJson);
            using var skusDoc = JsonDocument.Parse(skusJson);
            var skuNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var sku in skusDoc.RootElement.GetProperty("value").EnumerateArray())
            {
                var id = sku.GetProperty("skuId").GetString() ?? string.Empty;
                var name = sku.TryGetProperty("skuPartNumber", out var n) ? n.GetString() ?? "SKU desconocido" : "SKU desconocido";
                skuNames[id] = name;
            }

            var counts = skuNames.Keys.ToDictionary(k => k, _ => 0, StringComparer.OrdinalIgnoreCase);
            int totalUsers = 0, enabledUsers = 0;
            var e5SkuIds = skusDoc.RootElement.GetProperty("value").EnumerateArray()
                .Where(s => s.TryGetProperty("skuPartNumber", out var part) && (part.GetString() ?? "").Contains("E5", StringComparison.OrdinalIgnoreCase))
                .Select(s => s.TryGetProperty("skuId", out var id) ? id.GetString() ?? "" : "")
                .Where(id => id.Length > 0).ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (var user in usersDoc.RootElement.GetProperty("value").EnumerateArray())
            {
                totalUsers++;
                if (user.TryGetProperty("accountEnabled", out var enabled) && enabled.ValueKind == JsonValueKind.True) enabledUsers++;
                if (!user.TryGetProperty("assignedLicenses", out var assigned) || assigned.ValueKind != JsonValueKind.Array) continue;
                foreach (var license in assigned.EnumerateArray())
                {
                    var id = license.TryGetProperty("skuId", out var skuId) ? skuId.GetString() : null;
                    if (id != null && counts.ContainsKey(id)) counts[id]++;
                }
            }

            var lines = new List<string>
            {
                "USUARIOS TOTALES CONSULTADOS: " + totalUsers,
                "USUARIOS CON CUENTA HABILITADA: " + enabledUsers,
                "ASIGNACIONES POR SKU (usuarios con el SKU asignado):"
            };
            foreach (var pair in counts.OrderByDescending(x => x.Value))
                lines.Add((skuNames.TryGetValue(pair.Key, out var name) ? name.Replace('_', ' ') : "SKU desconocido") + ": " + pair.Value.ToString("N0"));
            _cachedModuleData["Resumen de licencias por usuario"] = string.Join(Environment.NewLine, lines);
        }
        catch (Exception ex)
        {
            _cachedModuleData["Resumen de licencias por usuario"] = "No se pudo calcular el resumen de asignaciones: " + ex.Message;
            LogDiagnostic("Error al calcular asignaciones de licencias: " + ex);
        }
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

    private readonly Dictionary<string, string> _cachedModuleData = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, string> _assistantUserIndex = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<string> _assistantE5Users = new();
    private readonly List<string> _assistantDisabledLicensedUsers = new();
    private string _lastAssistantTopic = string.Empty;

    private async void Navigate_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.Tag is not string module) return;

        if (module == "Asistente IA local")
        {
            AssistantPopup.Visibility = AssistantPopup.Visibility == Visibility.Visible ? Visibility.Collapsed : Visibility.Visible;
            AssistantQuestionBox.Focus();
            return;
        }

        if (module == "Overview")
        {
            OverviewContent.Visibility = Visibility.Visible;
            ModuleContent.Visibility = Visibility.Collapsed;
            MainScrollViewer.ScrollToTop();
            ModulePageTitle.Text = "M365 Intelligence Center";
            return;
        }

        if (_auth is null)
        {
            ShowText("No hay sesión activa. Conecta primero con Microsoft 365.");
            return;
        }

        RefreshButton.IsEnabled = false;
        try
        {
            SetStatus("CONSULTANDO: " + module.ToUpperInvariant(), "#FFB454");
            ModuleStatusValue.Text = "Consultando…";
            ModulePageTitle.Text = module;
            ModulePageSubtitle.Text = "Consultando datos reales del tenant SCA mediante Microsoft Graph.";
            OverviewContent.Visibility = Visibility.Collapsed;
            ModuleContent.Visibility = Visibility.Visible;
            MainScrollViewer.ScrollToTop();

            string title = module;
            string content;
            switch (module)
            {
                case "Salud del tenant":
                    title = "Radar de disponibilidad";
                    content = _cachedModuleData.TryGetValue("Salud de servicios", out var healthData)
                        ? healthData : await GraphGetAsync("admin/serviceAnnouncement/healthOverviews", HealthScopes);
                    _cachedModuleData["Salud de servicios"] = content;
                    await LoadHealthDashboardAsync(content);
                    break;
                case "Identidad y seguridad":
                    title = "Identidad y exposición";
                    content = _cachedModuleData.TryGetValue("Usuarios y asignaciones", out var userData)
                        ? userData : await GraphGetPagedAsync("users?$select=id,displayName,userPrincipalName,mail,accountEnabled,assignedLicenses&$top=999", UserScopes, 10);
                    _cachedModuleData["Usuarios y asignaciones"] = content;
                    break;
                case "Exchange Online":
                    title = "Exchange · Estado de integración";
                    content = "La conexión de Exchange Online PowerShell aún no está implementada en esta versión. No se mostrarán buzones, reglas ni trazas ficticias. La integración requerirá un flujo autenticado específico de Exchange y sus permisos.";
                    break;
                case "SharePoint y OneDrive":
                    title = "Mapa de colaboración";
                    content = _cachedModuleData.TryGetValue("Sitios SharePoint", out var siteData)
                        ? siteData : await GraphGetPagedAsync("sites?search=*&$top=200", SiteScopes, 10);
                    _cachedModuleData["Sitios SharePoint"] = content;
                    break;
                case "Microsoft Teams":
                    title = "Teams · Estado de integración";
                    content = "La consulta de calidad de llamadas y uso de Teams aún no está implementada. No se muestran datos simulados. Se requiere integrar los endpoints de informes y Call Records con sus permisos correspondientes.";
                    break;
                case "Licencias":
                    title = "Economía y asignación de licencias";
                    content = _cachedModuleData.TryGetValue("Resumen de licencias por usuario", out var licenseData)
                        ? licenseData : "No se ha podido generar el resumen de asignaciones. Actualiza la inteligencia del tenant.";
                    break;
                case "Auditoría y cambios":
                    title = "Línea temporal de cambios";
                    content = _cachedModuleData.TryGetValue("Resumen de auditoría", out var auditSummary)
                        ? auditSummary : "No hay eventos de auditoría disponibles en la última recopilación.";
                    break;
                case "Automatizaciones":
                    title = "Centro de acciones gobernadas";
                    content = "En esta versión el centro es de solo lectura. Aquí se prepararán recomendaciones y flujos con confirmación explícita antes de ejecutar cambios. No se ejecutan acciones en el tenant.";
                    break;
                case "Configuración":
                    title = "Conexión y gobierno";
                    content = "Tenant: " + TenantId + Environment.NewLine +
                        "Client ID: " + _clientId + Environment.NewLine +
                        "Permisos delegados: User.Read, Organization.Read.All, User.Read.All, ServiceHealth.Read.All, Sites.Read.All, AuditLog.Read.All" + Environment.NewLine +
                        "Configuración local: " + ConfigPath();
                    break;
                default:
                    title = module;
                    content = "Módulo no reconocido.";
                    break;
            }

            _cachedModuleData[module] = content;
            RenderModulePage(title, content);
            ModuleStatusValue.Text = content.StartsWith("CONSULTA NO DISPONIBLE", StringComparison.OrdinalIgnoreCase) || content.Contains("aún no está implementada", StringComparison.OrdinalIgnoreCase) || content.Contains("aún no está implementado", StringComparison.OrdinalIgnoreCase) ? "Integración pendiente / no disponible" : (content.Contains("No hay eventos", StringComparison.OrdinalIgnoreCase) || content.Contains("No hay registros", StringComparison.OrdinalIgnoreCase) ? "Sin registros en la muestra" : "Datos consultados");
            ModuleUpdatedValue.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            LastCollectionValue.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            SetStatus("CONECTADO · SCA", "#7ED6A5");
        }
        catch (Exception ex)
        {
            ModuleStatusValue.Text = "Error de consulta";
            ModuleSummaryText.Text = "No se pudo completar la consulta: " + ex.Message;
            ModuleItems.ItemsSource = null;
            ModuleEmptyText.Visibility = Visibility.Visible;
            ModuleRawText.Text = ex.ToString();
            SetStatus("ERROR EN: " + module.ToUpperInvariant(), "#FF7777");
            LogDiagnostic("Error en módulo " + module + ": " + ex);
        }
        finally { RefreshButton.IsEnabled = true; }
    }

    private void BackToOverview_Click(object sender, RoutedEventArgs e)
    {
        ModuleContent.Visibility = Visibility.Collapsed;
        OverviewContent.Visibility = Visibility.Visible;
        MainScrollViewer.ScrollToTop();
    }

    private void RenderModulePage(string title, string content)
    {
        ModulePageTitle.Text = title;
        ModuleRawText.Text = content;
        var rows = new List<object>();
        string summary = content;
        int count = 0;

        try
        {
            using var doc = JsonDocument.Parse(content);
            JsonElement values;
            if (doc.RootElement.ValueKind == JsonValueKind.Array) values = doc.RootElement;
            else if (doc.RootElement.TryGetProperty("value", out var array) && array.ValueKind == JsonValueKind.Array) values = array;
            else values = default;

            if (values.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in values.EnumerateArray().Take(250))
                {
                    string Read(params string[] names)
                    {
                        foreach (var name in names)
                            if (item.ValueKind == JsonValueKind.Object && item.TryGetProperty(name, out var value) && value.ValueKind != JsonValueKind.Null)
                                return value.ValueKind == JsonValueKind.String ? value.GetString() ?? "" : value.ToString();
                        return "";
                    }

                    var rowTitle = Read("displayName", "name", "service", "activityDisplayName", "userPrincipalName", "id");
                    var detail = Read("userPrincipalName", "webUrl", "status", "operationType", "description", "mail");
                    var meta = Read("accountEnabled", "createdDateTime", "activityDateTime", "lastModifiedDateTime");
                    if (string.IsNullOrWhiteSpace(rowTitle)) rowTitle = "Registro " + (count + 1);
                    rows.Add(new { Title = rowTitle, Detail = detail, Meta = meta });
                    count++;
                }
                summary = "Se han preparado " + count.ToString("N0") + " registros para esta vista. La respuesta original de Microsoft Graph queda disponible en el apartado técnico.";
            }
            else
            {
                summary = content;
            }
        }
        catch (JsonException)
        {
            summary = content;
            if (content.Length > 700) summary = content[..700] + "…";
        }

        ModuleCountValue.Text = count > 0 ? count.ToString("N0") : "—";
        ModuleSummaryText.Text = summary;
        ModuleItems.ItemsSource = rows;
        ModuleEmptyText.Visibility = rows.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    private void AssistantFab_Click(object sender, RoutedEventArgs e)
    {
        AssistantPopup.Visibility = AssistantPopup.Visibility == Visibility.Visible ? Visibility.Collapsed : Visibility.Visible;
        if (AssistantPopup.Visibility == Visibility.Visible) AssistantQuestionBox.Focus();
    }

    private void AssistantClose_Click(object sender, RoutedEventArgs e) => AssistantPopup.Visibility = Visibility.Collapsed;

    private void AssistantClear_Click(object sender, RoutedEventArgs e)
    {
        AssistantChatMessages.Children.Clear();
        _lastAssistantTopic = string.Empty;
        AddAssistantBubble("Conversación nueva. Tengo cargados los datos de la última sincronización. Puedes preguntarme por usuarios, licencias, servicios, sitios o cambios.", false);
        AssistantQuestionBox.Clear();
        AssistantQuestionBox.Focus();
    }

    private void AssistantSuggestion_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button b && b.Tag is string prompt)
        {
            AssistantQuestionBox.Text = prompt;
            SendAssistantQuestion();
        }
    }

    private void AssistantSend_Click(object sender, RoutedEventArgs e) => SendAssistantQuestion();

    private void AssistantQuestion_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        if (e.Key == System.Windows.Input.Key.Enter && !System.Windows.Input.Keyboard.Modifiers.HasFlag(System.Windows.Input.ModifierKeys.Shift))
        {
            e.Handled = true;
            SendAssistantQuestion();
        }
    }

    private async void SendAssistantQuestion()
    {
        var question = AssistantQuestionBox.Text.Trim();
        if (question.Length == 0) return;
        var normalizedQuestion = NormalizeAssistantText(question);
        if (normalizedQuestion.Contains("e5") || normalizedQuestion.Contains("licencia")) _lastAssistantTopic = "licencias";
        else if (normalizedQuestion.Contains("servicio") || normalizedQuestion.Contains("degrad")) _lastAssistantTopic = "servicios";
        else if (normalizedQuestion.Contains("sharepoint") || normalizedQuestion.Contains("sitio")) _lastAssistantTopic = "sharepoint";
        else if (normalizedQuestion.Contains("auditoria") || normalizedQuestion.Contains("cambio")) _lastAssistantTopic = "auditoria";
        else if ((normalizedQuestion.Contains("usuario") || normalizedQuestion.Contains("cuenta")) &&
                 !normalizedQuestion.Contains("estos") && !normalizedQuestion.Contains("nombres") && !normalizedQuestion.Contains("siguientes")) _lastAssistantTopic = "usuarios";
        AssistantQuestionBox.Clear();
        AssistantSendButton.IsEnabled = false;
        AssistantQuestionBox.IsEnabled = false;
        AddAssistantBubble(question, true);
        var waiting = AddAssistantBubble("Analizando la petición y preparando el resultado…", false);
        AssistantChatScroll.ScrollToEnd();

        try
        {
            if (normalizedQuestion.Contains("csv") || normalizedQuestion.Contains("excel") || normalizedQuestion.Contains("exporta") || normalizedQuestion.Contains("descarga"))
            {
                var exportResult = ExportAssistantCsv(question);
                if (waiting.Child is TextBlock exportText) exportText.Text = exportResult;
            }
            else
            {
                var snapshot = _cachedModuleData
                    .Where(kv => kv.Key.StartsWith("Resumen", StringComparison.OrdinalIgnoreCase) ||
                                 kv.Key == "Salud de servicios" || kv.Key == "Resumen de licencias por usuario" ||
                                 kv.Key == "Resumen de cuentas con posible desperdicio")
                    .ToDictionary(kv => kv.Key, kv => kv.Value);
                var userIndex = _assistantUserIndex.ToArray();
                var e5Users = _assistantE5Users.ToArray();
                var disabledUsers = _assistantDisabledLicensedUsers.ToArray();
                var lastTopic = _lastAssistantTopic;
                var answer = await Task.Run(() => BuildLocalAssistantAnswer(question, snapshot, userIndex, e5Users, disabledUsers, lastTopic));
                if (waiting.Child is TextBlock waitingText) waitingText.Text = answer;
            }
        }
        catch (Exception ex)
        {
            if (waiting.Child is TextBlock waitingText) waitingText.Text = "No he podido completar la petición: " + ex.Message;
            LogDiagnostic("Error en el asistente: " + ex);
        }
        finally
        {
            AssistantSendButton.IsEnabled = true;
            AssistantQuestionBox.IsEnabled = true;
            AssistantQuestionBox.Focus();
            AssistantChatScroll.ScrollToEnd();
        }
    }

    private string ExportAssistantCsv(string question)
    {
        var q = NormalizeAssistantText(question);
        var rows = new List<string>();
        string fileName = "Kyndryl-M365-Export-" + DateTime.Now.ToString("yyyyMMdd-HHmm") + ".csv";
        string[] headers;

        if ((q.Contains("e5") || _lastAssistantTopic == "licencias") && _assistantE5Users.Count > 0 &&
            (q.Contains("usuario") || q.Contains("estos") || q.Contains("nombre") || q.Contains("e5") || q.Contains("csv") || q.Contains("excel")))
        {
            headers = new[] { "Nombre", "UPN", "Licencia" };
            foreach (var item in _assistantE5Users)
            {
                var open = item.LastIndexOf(" (", StringComparison.Ordinal);
                var name = open > 0 ? item[..open] : item;
                var upn = open > 0 && item.EndsWith(")", StringComparison.Ordinal) ? item[(open + 2)..^1] : "";
                rows.Add(Csv(name) + "," + Csv(upn) + "," + Csv("E5"));
            }
            fileName = "Usuarios-con-licencia-E5-" + DateTime.Now.ToString("yyyyMMdd-HHmm") + ".csv";
        }
        else if ((q.Contains("deshabilitad") || q.Contains("inactiv") || q.Contains("sin usar") || q.Contains("desperdicio")) &&
                 _assistantDisabledLicensedUsers.Count > 0)
        {
            headers = new[] { "Cuenta", "Licencias asignadas" };
            foreach (var item in _assistantDisabledLicensedUsers)
            {
                var parts = item.Split(" — ", 2, StringSplitOptions.None);
                rows.Add(Csv(parts[0]) + "," + Csv(parts.Length > 1 ? parts[1] : ""));
            }
            fileName = "Cuentas-deshabilitadas-con-licencia-" + DateTime.Now.ToString("yyyyMMdd-HHmm") + ".csv";
        }
        else if (q.Contains("sitio") || q.Contains("sharepoint") || q.Contains("onedrive") || _lastAssistantTopic == "sharepoint")
        {
            headers = new[] { "Nombre", "URL", "Fecha creación", "Última modificación", "Descripción" };
            if (!_cachedModuleData.TryGetValue("Sitios SharePoint", out var json))
                throw new InvalidOperationException("SharePoint no se ha podido consultar. Revisa el estado del módulo antes de exportar.");
            using var doc = JsonDocument.Parse(json);
            foreach (var site in doc.RootElement.GetProperty("value").EnumerateArray())
            {
                string Read(string key) => site.TryGetProperty(key, out var v) ? v.ToString() : "";
                rows.Add(string.Join(",", new[] { Csv(Read("displayName")), Csv(Read("webUrl")), Csv(Read("createdDateTime")), Csv(Read("lastModifiedDateTime")), Csv(Read("description")) }));
            }
            fileName = "Sitios-SharePoint-" + DateTime.Now.ToString("yyyyMMdd-HHmm") + ".csv";
        }
        else if (q.Contains("auditoria") || q.Contains("cambio") || _lastAssistantTopic == "auditoria")
        {
            headers = new[] { "Fecha", "Actividad", "Actor", "Resultado", "Categoría" };
            if (!_cachedModuleData.TryGetValue("Auditoría de directorio", out var json))
                throw new InvalidOperationException("Auditoría no está disponible en esta recopilación.");
            using var doc = JsonDocument.Parse(json);
            foreach (var item in doc.RootElement.GetProperty("value").EnumerateArray())
            {
                string Read(string key) => item.TryGetProperty(key, out var v) ? v.ToString() : "";
                var actor = "";
                if (item.TryGetProperty("initiatedBy", out var by) && by.TryGetProperty("user", out var user) && user.TryGetProperty("userPrincipalName", out var upn)) actor = upn.GetString() ?? "";
                rows.Add(string.Join(",", new[] { Csv(Read("activityDateTime")), Csv(Read("activityDisplayName")), Csv(actor), Csv(Read("result")), Csv(Read("category")) }));
            }
            fileName = "Auditoria-directorio-" + DateTime.Now.ToString("yyyyMMdd-HHmm") + ".csv";
        }
        else if (q.Contains("servicio") || q.Contains("degrad") || _lastAssistantTopic == "servicios")
        {
            headers = new[] { "Servicio", "Estado", "Id" };
            if (!_cachedModuleData.TryGetValue("Salud de servicios", out var json))
                throw new InvalidOperationException("Service Health no está disponible en esta recopilación.");
            using var doc = JsonDocument.Parse(json);
            foreach (var item in doc.RootElement.GetProperty("value").EnumerateArray())
            {
                string Read(string key) => item.TryGetProperty(key, out var v) ? v.ToString() : "";
                var status = Read("status");
                if (!status.Equals("serviceOperational", StringComparison.OrdinalIgnoreCase) &&
                    !status.Equals("serviceRestored", StringComparison.OrdinalIgnoreCase))
                    rows.Add(string.Join(",", new[] { Csv(Read("service")), Csv(status), Csv(Read("id")) }));
            }
            fileName = "Servicios-no-operativos-" + DateTime.Now.ToString("yyyyMMdd-HHmm") + ".csv";
        }
        else
        {
            headers = new[] { "Nombre", "UPN", "Estado", "Licencias asignadas" };
            if (!_cachedModuleData.TryGetValue("Usuarios y asignaciones", out var json))
                throw new InvalidOperationException("El directorio de usuarios no está disponible.");
            using var usersDoc = JsonDocument.Parse(json);
            var skuNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (_cachedModuleData.TryGetValue("Catálogo de licencias", out var skuJson))
            {
                using var skuDoc = JsonDocument.Parse(skuJson);
                foreach (var sku in skuDoc.RootElement.GetProperty("value").EnumerateArray())
                    skuNames[sku.GetProperty("skuId").GetString() ?? ""] = sku.TryGetProperty("skuPartNumber", out var part) ? part.GetString() ?? "" : "";
            }
            foreach (var user in usersDoc.RootElement.GetProperty("value").EnumerateArray())
            {
                string Read(string key) => user.TryGetProperty(key, out var v) ? v.ToString() : "";
                var enabled = Read("accountEnabled") == "True" ? "Habilitada" : "Deshabilitada";
                if (q.Contains("deshabilitad") && enabled != "Deshabilitada") continue;
                if (q.Contains("habilitad") && !q.Contains("deshabilitad") && enabled != "Habilitada") continue;
                var assigned = new List<string>();
                if (user.TryGetProperty("assignedLicenses", out var licenses) && licenses.ValueKind == JsonValueKind.Array)
                    foreach (var license in licenses.EnumerateArray())
                    {
                        var id = license.TryGetProperty("skuId", out var sku) ? sku.GetString() ?? "" : "";
                        if (skuNames.TryGetValue(id, out var name)) assigned.Add(name);
                    }
                rows.Add(string.Join(",", new[] { Csv(Read("displayName")), Csv(Read("userPrincipalName")), Csv(enabled), Csv(string.Join("; ", assigned)) }));
            }
            fileName = "Usuarios-M365-" + DateTime.Now.ToString("yyyyMMdd-HHmm") + ".csv";
        }

        var dialog = new Microsoft.Win32.SaveFileDialog { FileName = fileName, Filter = "CSV UTF-8 (*.csv)|*.csv", DefaultExt = ".csv", AddExtension = true };
        if (dialog.ShowDialog(this) != true) return "Exportación cancelada. No se ha creado ningún archivo.";
        File.WriteAllText(dialog.FileName, "\uFEFF" + string.Join(Environment.NewLine, new[] { string.Join(",", headers) }.Concat(rows)), new UTF8Encoding(true));
        LogDiagnostic("Exportación CSV creada: " + dialog.FileName + " (" + rows.Count + " filas)");
        return "CSV creado correctamente.\\nRegistros exportados: " + rows.Count.ToString("N0") + "\\nArchivo: " + dialog.FileName;
    }

    private static string Csv(string? value) => "\"" + (value ?? "").Replace("\"", "\"\"") + "\"";

    private Border AddAssistantBubble(string message, bool user)
    {
        var border = new Border
        {
            Background = new SolidColorBrush(user ? Color.FromRgb(255, 106, 0) : Color.FromRgb(27, 43, 58)),
            CornerRadius = new CornerRadius(12),
            Padding = new Thickness(12),
            Margin = user ? new Thickness(45, 0, 0, 10) : new Thickness(0, 0, 28, 10),
            HorizontalAlignment = user ? HorizontalAlignment.Right : HorizontalAlignment.Left,
            MaxWidth = 365
        };
        border.Child = new TextBlock
        {
            Text = message,
            Foreground = new SolidColorBrush(user ? Color.FromRgb(16, 24, 32) : Color.FromRgb(225, 234, 241)),
            FontSize = 12,
            TextWrapping = TextWrapping.Wrap
        };
        AssistantChatMessages.Children.Add(border);
        return border;
    }

    private static string BuildLocalAssistantAnswer(string question, IReadOnlyDictionary<string, string> data, KeyValuePair<string, string>[] userIndex, string[] e5Users, string[] disabledLicensedUsers, string lastTopic)
    {
        if (data.Count == 0)
            return "Todavía no tengo datos recopilados. Actualiza la inteligencia del tenant y vuelve a preguntarme.";

        var q = NormalizeAssistantText(question);
        var licenseSummary = data.TryGetValue("Resumen de licencias por usuario", out var ls) ? ls : "";

        bool asksForNames = q.Contains("dime nombres") || q.Contains("dame nombres") ||
            q.Contains("que nombres") || q.Contains("quienes son") || q.Contains("lista de usuarios") ||
            q.Contains("muestrame los usuarios");
        if (asksForNames && lastTopic == "licencias" && e5Users.Length > 0)
            return "USUARIOS CON LICENCIA E5 · ÚLTIMA SINCRONIZACIÓN\n\n" +
                string.Join("\n", e5Users.Take(50).Select((name, index) => (index + 1).ToString() + ". " + name)) +
                (e5Users.Length > 50 ? "\n\nMostrando 50 de " + e5Users.Length.ToString("N0") + " usuarios. Pídeme otra página para continuar." : "\n\nTotal: " + e5Users.Length.ToString("N0") + " usuarios.") +
                "\n\nFuente: asignaciones de licencia de Microsoft Entra ID.";
        if (asksForNames && lastTopic == "usuarios" && userIndex.Length > 0)
            return "USUARIOS RECOPILADOS · MUESTRA DEL DIRECTORIO\n\n" +
                string.Join("\n", userIndex.Where(x => x.Key.Contains("@")).Take(30).Select(x => "• " + x.Key)) +
                "\n\nLa búsqueda puede concretarse por nombre, UPN o correo.";


        bool asksAboutSpecificUser = q.Contains("el usuario", StringComparison.Ordinal) ||
            q.Contains("este usuario", StringComparison.Ordinal) || q.Contains("la cuenta", StringComparison.Ordinal) ||
            q.Contains("tiene licencia", StringComparison.Ordinal) || q.Contains("tiene asignada", StringComparison.Ordinal);
        var emailMatch = Regex.Match(question, @"[A-Z0-9._%+-]+@[A-Z0-9.-]+\.[A-Z]{2,}", RegexOptions.IgnoreCase);
        if (emailMatch.Success)
        {
            var emailKey = NormalizeAssistantText(emailMatch.Value);
            var matchedUser = userIndex.FirstOrDefault(x => x.Key == emailKey);
            if (!string.IsNullOrWhiteSpace(matchedUser.Key))
                return "He localizado la cuenta en el directorio:\n\n" + matchedUser.Value +
                    "\n\nFuente: Microsoft Entra ID · última sincronización.";
        }
        var namedUser = userIndex.Where(x => x.Key.Length >= 4 && !x.Key.Contains("@") && q.Contains(x.Key, StringComparison.Ordinal))
            .OrderByDescending(x => x.Key.Length).FirstOrDefault();
        if (!string.IsNullOrWhiteSpace(namedUser.Key))
            return "He localizado al usuario que mencionas:\n\n" + namedUser.Value +
                "\n\nFuente: Microsoft Entra ID · última sincronización.";

        if (asksAboutSpecificUser)
        {
            if (!emailMatch.Success)
                return "Claro. ¿De qué usuario hablamos? Indícame su UPN o correo corporativo y comprobaré si tiene licencias asignadas, cuáles son y si su cuenta está habilitada.";
            var key = NormalizeAssistantText(emailMatch.Value);
            var user = userIndex.FirstOrDefault(x => x.Key == key);
            if (string.IsNullOrWhiteSpace(user.Key))
                return "No encuentro " + emailMatch.Value + " en los usuarios recuperados durante la última sincronización. Comprueba el UPN o actualiza los datos.";
            return "He encontrado la cuenta " + emailMatch.Value + ".\n\n" + user.Value +
                "\n\nFuente: asignaciones de licencia y estado de cuenta de Microsoft Entra ID, obtenidos en la última sincronización.";
        }

        if (q.Contains("e5", StringComparison.Ordinal) || q.Contains("licencia", StringComparison.Ordinal) ||
            q.Contains("sku", StringComparison.Ordinal) || q.Contains("licencias", StringComparison.Ordinal))
        {
            var licenseLines = licenseSummary.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            if (q.Contains("e5", StringComparison.Ordinal))
            {
                if ((q.Contains("quien") || q.Contains("usuarios") || q.Contains("nombres") || q.Contains("lista")) && e5Users.Length > 0)
                    return "USUARIOS CON LICENCIA E5 · " + e5Users.Length.ToString("N0") + " RESULTADOS\n\n" +
                        string.Join("\n", e5Users.Take(50).Select((name, index) => (index + 1).ToString() + ". " + name)) +
                        (e5Users.Length > 50 ? "\n\nMostrando 50 de " + e5Users.Length.ToString("N0") + ". Pídeme «siguientes» para continuar." : "") +
                        "\n\nFuente: asignaciones de licencia de Microsoft Entra ID.";
                var e5 = licenseLines.Where(line => NormalizeAssistantText(line).Contains("e5", StringComparison.Ordinal) &&
                    !NormalizeAssistantText(line).Contains("usuarios totales", StringComparison.Ordinal)).ToArray();
                if (e5.Length > 0)
                    return "En la última sincronización he encontrado estas asignaciones E5:\n\n" +
                        string.Join("\n", e5.Select(line => "• " + line.Trim())) +
                        "\n\nEl recuento indica usuarios con el SKU asignado, no consumo activo. Fuente: Microsoft Entra ID.";
            }

            var cleanLines = licenseLines.Where(line => line.Contains(":", StringComparison.Ordinal) &&
                !line.StartsWith("ASIGNACIONES", StringComparison.OrdinalIgnoreCase)).Take(12).ToArray();
            if (cleanLines.Length > 0)
                return "Este es el resumen de licencias del tenant:\n\n" + string.Join("\n", cleanLines.Select(line => "• " + line.Trim())) +
                    "\n\nSon asignaciones detectadas en Entra ID. No equivale necesariamente a uso efectivo de cada servicio.";
        }

        if (q.Contains("cuantos usuarios", StringComparison.Ordinal) || q.Contains("numero de usuarios", StringComparison.Ordinal) ||
            q.Contains("usuarios tenemos", StringComparison.Ordinal) || q.Contains("usuarios hay", StringComparison.Ordinal))
        {
            var lines = licenseSummary.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Where(line => line.StartsWith("USUARIOS ", StringComparison.OrdinalIgnoreCase)).ToArray();
            if (lines.Length > 0) return "Según la última sincronización del directorio:\n\n" + string.Join("\n", lines.Select(x => "• " + x)) +
                "\n\nFuente: Microsoft Graph · users.";
        }

        if (q.Contains("ocupa mas") || q.Contains("mas espacio") || q.Contains("mayor espacio") ||
            q.Contains("almacenamiento") || q.Contains("storage") || q.Contains("mas grande"))
        {
            return "No puedo identificar todavía el sitio que más almacenamiento consume. La recopilación actual consulta el inventario de sitios de Graph, pero no recupera el uso de almacenamiento por sitio.\\n\\n" +
                "Para responder con datos reales hay que incorporar el informe de uso de SharePoint (Reports API: getSharePointSiteUsageDetail), solicitar el permiso delegado Reports.Read.All y añadir columnas de almacenamiento usado, cuota y última actividad.\\n\\n" +
                "No voy a ordenar los sitios por tamaño usando fechas, nombres o número de sitios: sería inventar el resultado.";
        }

        bool asksProactive = q.Contains("arreglar") || q.Contains("mejorar") || q.Contains("proactiv") ||
            q.Contains("prioriza") || q.Contains("prioridad") || q.Contains("que harias") ||
            q.Contains("por donde empiezo") || q.Contains("recomend") || q.Contains("oportunidad");
        if (asksProactive)
        {
            var actions = new List<string>();
            var healthSummary = data.TryGetValue("Resumen de Service Health", out var h) ? h : "";
            if (!string.IsNullOrWhiteSpace(healthSummary) &&
                !NormalizeAssistantText(healthSummary).Contains("no se han detectado servicios degradados"))
                actions.Add("1. SALUD DEL SERVICIO · Revisar primero los servicios que Microsoft marca como no operativos.\\n   Evidencia: " + healthSummary.Replace("\\n", "\\n   ") +
                    "\\n   Siguiente paso: abrir el detalle del servicio afectado, comprobar el impacto y registrar seguimiento.");
            if (disabledLicensedUsers.Length > 0)
                actions.Add("2. OPTIMIZACIÓN DE LICENCIAS · Revisar las cuentas deshabilitadas que aún conservan licencias.\\n   Evidencia: " +
                    disabledLicensedUsers.Length.ToString("N0") + " cuentas detectadas.\\n   Siguiente paso: validar con el responsable si deben conservar la licencia; no retirarla automáticamente.");
            if (e5Users.Length > 0)
                actions.Add("3. GOBIERNO DE LICENCIAS · Contrastar las asignaciones E5 con la necesidad real de cada usuario.\\n   Evidencia: " +
                    e5Users.Length.ToString("N0") + " usuarios con E5 asignada.\\n   Siguiente paso: segmentar por departamento/uso antes de proponer cambios.");
            var auditSummary = data.TryGetValue("Resumen de auditoría", out var audit) ? audit : "";
            if (!string.IsNullOrWhiteSpace(auditSummary) &&
                !NormalizeAssistantText(auditSummary).Contains("no hay eventos"))
                actions.Add("4. TRAZABILIDAD · Revisar los últimos eventos de auditoría recuperados y validar los cambios administrativos.\\n   Evidencia: " + auditSummary.Replace("\\n", "\\n   "));
            else
                actions.Add("4. AUDITORÍA · La última recopilación no contiene eventos. Revisar el permiso AuditLog.Read.All, el rango temporal y la disponibilidad de registros antes de concluir que no hubo cambios.");
            actions.Add("5. SHAREPOINT · El inventario recuperado contiene " +
                (data.TryGetValue("Resumen de SharePoint", out var siteSummary) ? siteSummary.Replace("Sitios recuperados: ", "").Replace(".", "") : "un número no disponible de sitios") +
                " sitios. El inventario actual no incluye almacenamiento por sitio ni actividad detallada; incorporar el informe de uso antes de priorizar limpieza.");
            return "MI PLAN PROACTIVO PARA EL TENANT · PRIORIZADO\\n\\n" +
                (actions.Count > 0 ? string.Join("\\n\\n", actions) : "No tengo suficientes datos válidos para priorizar acciones. Ejecuta una actualización y revisa los módulos que aparecen como no disponibles.") +
                "\\n\\nPuedo preparar un CSV de cualquiera de estas listas. Las recomendaciones son candidatas a revisión: no se ejecuta ningún cambio en el tenant.";
        }

        if (q.Contains("sitio", StringComparison.Ordinal) || q.Contains("sharepoint", StringComparison.Ordinal) || q.Contains("onedrive", StringComparison.Ordinal))
        {
            var siteLine = data.TryGetValue("Resumen de SharePoint", out var sites) ? sites : "No hay resumen de sitios disponible.";
            return "En colaboración he recuperado estos datos:\n\n" + siteLine +
                "\n\nFuente: Microsoft Graph · sites. El recuento corresponde a los sitios devueltos por la consulta.";
        }

        if (q.Contains("degrad", StringComparison.Ordinal) || q.Contains("interrump", StringComparison.Ordinal) ||
            q.Contains("servicio", StringComparison.Ordinal) || q.Contains("salud", StringComparison.Ordinal) ||
            q.Contains("problema", StringComparison.Ordinal) || q.Contains("incidencia", StringComparison.Ordinal))
        {
            if (data.TryGetValue("Resumen de Service Health", out var health))
                return "Esto es lo que Microsoft comunica sobre el estado de los servicios:\n\n" + health +
                    "\n\nFuente: Microsoft 365 Service Communications API. Son estados publicados por Microsoft.";
        }

        if ((q.Contains("deshabilitad") || q.Contains("cuentas inactivas") || q.Contains("licencias sin usar") || q.Contains("desperdicio")) &&
            (q.Contains("nombre") || q.Contains("quien") || q.Contains("lista") || q.Contains("cuentas") || q.Contains("usuarios")))
        {
            if (disabledLicensedUsers.Length == 0)
                return "No hay cuentas deshabilitadas con licencias asignadas en la muestra recuperada.";
            return "CUENTAS DESHABILITADAS QUE CONSERVAN LICENCIAS\n\n" +
                string.Join("\n", disabledLicensedUsers.Take(50).Select((name, index) => (index + 1).ToString() + ". " + name)) +
                "\n\nTotal detectado: " + disabledLicensedUsers.Length.ToString("N0") +
                ". Son candidatas a revisión, no una orden de retirada automática.";
        }

        if (q.Contains("deshabilitad", StringComparison.Ordinal) || q.Contains("desperdicio", StringComparison.Ordinal) ||
            q.Contains("optimizar", StringComparison.Ordinal) || q.Contains("licencia sin usar", StringComparison.Ordinal) ||
            q.Contains("ahorrar", StringComparison.Ordinal) || q.Contains("coste", StringComparison.Ordinal))
        {
            var waste = data.TryGetValue("Resumen de cuentas con posible desperdicio", out var w) ? w : "No hay datos suficientes para calcular este indicador.";
            return "He cruzado el estado de las cuentas con las licencias asignadas:\n\n" + waste +
                "\n\nSon candidatos a revisión, no una orden para retirar licencias automáticamente.";
        }

        if (q.Contains("auditor", StringComparison.Ordinal) || q.Contains("cambio", StringComparison.Ordinal) ||
            q.Contains("actividad", StringComparison.Ordinal) || q.Contains("quien", StringComparison.Ordinal))
        {
            var audit = data.TryGetValue("Resumen de auditoría", out var a) ? a : "No hay eventos de auditoría disponibles.";
            return "En la última muestra de auditoría aparecen estos cambios:\n\n" + audit +
                "\n\nFuente: Microsoft Graph · directoryAudits. La muestra está limitada a los eventos recuperados.";
        }

        return "Puedo ayudarte a investigar el tenant con los datos que ya he recopilado. Por ejemplo, puedes preguntarme por usuarios, licencias E5, una cuenta concreta (indicando su correo), sitios SharePoint, servicios degradados, cambios recientes o licencias asignadas a cuentas deshabilitadas. Si una pregunta necesita identificar a una persona, te pediré el UPN en lugar de inventar una respuesta.";
    }

    private void BuildAssistantUserIndex()
    {
        _assistantUserIndex.Clear();
        _assistantE5Users.Clear();
        _assistantDisabledLicensedUsers.Clear();
        if (!_cachedModuleData.TryGetValue("Usuarios y asignaciones", out var usersJson) ||
            !_cachedModuleData.TryGetValue("Catálogo de licencias", out var skusJson)) return;

        try
        {
            using var usersDoc = JsonDocument.Parse(usersJson);
            using var skusDoc = JsonDocument.Parse(skusJson);
            var skuNames = skusDoc.RootElement.GetProperty("value").EnumerateArray()
                .ToDictionary(s => s.GetProperty("skuId").GetString() ?? "",
                    s => s.TryGetProperty("skuPartNumber", out var p) ? (p.GetString() ?? "SKU desconocido").Replace('_', ' ') : "SKU desconocido",
                    StringComparer.OrdinalIgnoreCase);

            var e5SkuIds = skusDoc.RootElement.GetProperty("value").EnumerateArray()
                .Where(s => s.TryGetProperty("skuPartNumber", out var part) && (part.GetString() ?? "").Contains("E5", StringComparison.OrdinalIgnoreCase))
                .Select(s => s.TryGetProperty("skuId", out var id) ? id.GetString() ?? "" : "")
                .Where(id => id.Length > 0).ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (var user in usersDoc.RootElement.GetProperty("value").EnumerateArray())
            {
                var upn = user.TryGetProperty("userPrincipalName", out var u) ? u.GetString() ?? "" : "";
                var display = user.TryGetProperty("displayName", out var d) ? d.GetString() ?? "" : "";
                var mail = user.TryGetProperty("mail", out var m) ? m.GetString() ?? "" : "";
                bool enabled = user.TryGetProperty("accountEnabled", out var e) && e.ValueKind == JsonValueKind.True;
                var assignedNames = new List<string>();
                if (user.TryGetProperty("assignedLicenses", out var assigned) && assigned.ValueKind == JsonValueKind.Array)
                    foreach (var license in assigned.EnumerateArray())
                    {
                        var id = license.TryGetProperty("skuId", out var skuId) ? skuId.GetString() ?? "" : "";
                        if (skuNames.TryGetValue(id, out var skuName)) assignedNames.Add(skuName);
                    }

                bool hasAnyAssignedLicense = user.TryGetProperty("assignedLicenses", out var allAssigned) &&
                    allAssigned.ValueKind == JsonValueKind.Array && allAssigned.GetArrayLength() > 0;
                if (!enabled && hasAnyAssignedLicense)
                    _assistantDisabledLicensedUsers.Add(display + " (" + upn + ") — " + string.Join(", ", assignedNames.Distinct()));

                var answer = "Nombre: " + display +
                    "\nUPN: " + upn +
                    "\nEstado: " + (enabled ? "habilitada" : "deshabilitada") +
                    "\nLicencias: " + (assignedNames.Count == 0 ? "ninguna detectada" : string.Join(", ", assignedNames.Distinct()));
                if (assignedNames.Any(name => name.Contains("E5", StringComparison.OrdinalIgnoreCase)) ||
                    (user.TryGetProperty("assignedLicenses", out var e5Assigned) && e5Assigned.ValueKind == JsonValueKind.Array &&
                     e5Assigned.EnumerateArray().Any(lic => lic.TryGetProperty("skuId", out var skuId) && e5SkuIds.Contains(skuId.GetString() ?? ""))))
                    _assistantE5Users.Add(display + " (" + upn + ")");

                foreach (var key in new[] { upn, mail, display }.Where(v => !string.IsNullOrWhiteSpace(v)))
                    _assistantUserIndex[NormalizeAssistantText(key)] = answer;
            }
        }
        catch (Exception ex) { LogDiagnostic("Error al crear índice de usuarios para el asistente: " + ex); }
    }

    private static string NormalizeAssistantText(string value)
    {
        var decomposed = value.ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(decomposed.Length);
        foreach (var ch in decomposed)
            if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark) builder.Append(ch);
        return builder.ToString().Normalize(NormalizationForm.FormC);
    }

    private async void Refresh_Click(object sender, RoutedEventArgs e)
    {
        if (_auth is null) { ShowText("Conecta primero con Microsoft 365."); return; }
        RefreshButton.IsEnabled = false;
        try { await PreloadTenantDataAsync(); }
        catch (Exception ex) { AddFinding("ALTA", "No se pudo completar la monitorización", ex.Message, "Revisa permisos Graph y consentimiento administrativo.", "Conexión", Brushes.Orange); }
        finally { RefreshButton.IsEnabled = true; }
    }

    private async Task LoadHealthDashboardAsync(string? preloadedJson = null)
    {
        SetStatus("ANALIZANDO SERVICIOS…", "#FFB454");
        ServiceEmptyText.Visibility = Visibility.Collapsed;
        FindingsEmptyText.Visibility = Visibility.Collapsed;
        var json = preloadedJson ?? await GraphGetAsync("admin/serviceAnnouncement/healthOverviews", HealthScopes);
        using var doc = JsonDocument.Parse(json);
        var values = doc.RootElement.GetProperty("value");
        _services.Clear();
        _findings.Clear();
        int issues = 0, critical = 0, high = 0, info = 0, operational = 0, degraded = 0, interrupted = 0;
        foreach (var item in values.EnumerateArray())
        {
            string name = item.TryGetProperty("service", out var n) ? n.GetString() ?? "Servicio" : "Servicio";
            string status = item.TryGetProperty("status", out var s) ? s.GetString() ?? "unknown" : "unknown";
            bool isOperational = status.Equals("serviceOperational", StringComparison.OrdinalIgnoreCase)
                || status.Equals("serviceRestored", StringComparison.OrdinalIgnoreCase);
            bool isInterrupted = status.Equals("serviceInterruption", StringComparison.OrdinalIgnoreCase);
            bool affected = !isOperational && !status.Equals("unknown", StringComparison.OrdinalIgnoreCase);
            if (isOperational) operational++;
            else if (isInterrupted) interrupted++;
            else if (affected) degraded++;
            string label = status switch {
                "serviceOperational" => "OPERATIVO",
                "serviceDegradation" => "DEGRADADO",
                "serviceInterruption" => "INTERRUMPIDO",
                "serviceRestored" => "RESTAURADO",
                "investigating" => "INVESTIGANDO",
                "extendedRecovery" => "RECUPERACIÓN",
                _ => status.ToUpperInvariant()
            };
            var brush = affected ? Brushes.OrangeRed : Brushes.MediumSeaGreen;
            _services.Add(new { Name = name, Detail = "Estado comunicado por Microsoft · " + status, Status = label, Score = affected ? 28d : 100d, BarBrush = brush, TextBrush = brush });
            if (affected)
            {
                issues++;
                bool severe = status.Equals("serviceInterruption", StringComparison.OrdinalIgnoreCase);
                if (severe) critical++; else high++;
                AddFinding(severe ? "CRÍTICA" : "ALTA", name + " · " + label,
                    "Microsoft Graph informa de un estado no operativo: " + status + ".",
                    "Abrir el Centro de administración de Microsoft 365, revisar el Service Health y seguir el incidente publicado por Microsoft.",
                    name, severe ? Brushes.IndianRed : Brushes.Orange);
            }
        }
        ServicesTotalValue.Text = values.GetArrayLength().ToString();
        ServiceOperationalValue.Text = operational.ToString();
        ServiceDegradedValue.Text = degraded.ToString();
        ServiceInterruptedValue.Text = interrupted.ToString();
        AlertsValue.Text = issues.ToString();
        TenantHealthValue.Text = issues == 0 ? "Saludable" : "Atención";
        TenantHealthValue.Foreground = issues == 0 ? Brushes.MediumSeaGreen : Brushes.Orange;
        int total = values.GetArrayLength();
        double operationalPct = total == 0 ? 0 : (double)operational / total * 100;
        double degradedPct = total == 0 ? 0 : (double)degraded / total * 100;
        double interruptedPct = total == 0 ? 0 : (double)interrupted / total * 100;
        OperationalBar.Value = operationalPct;
        DegradedBar.Value = degradedPct;
        InterruptedBar.Value = interruptedPct;
        OperationalPercent.Text = operationalPct.ToString("0") + "%";
        DegradedPercent.Text = degradedPct.ToString("0") + "%";
        InterruptedPercent.Text = interruptedPct.ToString("0") + "%";
        if (issues == 0)
            AddFinding("OK", "No se detectan incidencias activas de servicio",
                "Todos los servicios devueltos por Microsoft figuran operativos o restaurados.",
                "Mantener la monitorización y volver a consultar ante avisos de usuarios.", "Salud M365", Brushes.MediumSeaGreen);
        if (_services.Count == 0) ServiceEmptyText.Visibility = Visibility.Visible;
        if (_findings.Count == 0) FindingsEmptyText.Visibility = Visibility.Visible;
        LastCollectionValue.Text = DateTime.Now.ToString("dd/MM HH:mm:ss");
        SetStatus("CONECTADO · SCA", "#7ED6A5");
        OutputBox.Text = "SALUD DE SERVICIOS MICROSOFT 365\nServicios recibidos: " + values.GetArrayLength() +
            "\nOperativos: " + operational + "\nDegradados: " + degraded + "\nInterrumpidos: " + interrupted +
            "\nIncidencias activas: " + issues + "\n\n" + JsonSerializer.Serialize(doc.RootElement, new JsonSerializerOptions { WriteIndented = true });
    }

    private void AddFinding(string severity, string title, string description, string recommendation, string area, Brush brush)
    {
        _findings.Add(new { Severity = severity, Title = title, Description = description, Recommendation = recommendation, Area = area, SeverityBrush = brush });
    }

    private void FindingInvestigate_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.Tag is not string area) return;
        var target = area switch
        {
            "Salud" or "Service Health" => "Salud del tenant",
            "Identidad" or "Entra" => "Identidad y seguridad",
            "Licencias" => "Licencias",
            "SharePoint" => "SharePoint y OneDrive",
            "Auditoría" => "Auditoría y cambios",
            "Exchange" => "Exchange Online",
            "Teams" => "Microsoft Teams",
            _ => "Identidad y seguridad"
        };
        var nav = new Button { Tag = target };
        Navigate_Click(nav, new RoutedEventArgs());
    }

    private void OpenM365_Click(object sender, RoutedEventArgs e) => Process.Start(new ProcessStartInfo("https://admin.microsoft.com") { UseShellExecute = true });
    private void OpenEntra_Click(object sender, RoutedEventArgs e) => Process.Start(new ProcessStartInfo("https://entra.microsoft.com") { UseShellExecute = true });

    private void ShowJson(string title, string json)
    {
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        var pretty = JsonSerializer.Serialize(root, new JsonSerializerOptions { WriteIndented = true });
        var count = root.ValueKind == JsonValueKind.Object &&
                    root.TryGetProperty("value", out var value) &&
                    value.ValueKind == JsonValueKind.Array ? value.GetArrayLength() : 1;
        LastCollectionValue.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        OutputBox.Text = title + "\nElementos devueltos: " + count + "\nHora: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + "\n\n" + pretty;
        if (root.ValueKind == JsonValueKind.Object && root.TryGetProperty("value", out var rows) && rows.ValueKind == JsonValueKind.Array)
            AlertsValue.Text = rows.GetArrayLength().ToString();
    }

    private void ShowText(string value) => OutputBox.Text = value;

    private static string LogPath()
    {
        var dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Kyndryl", "M365ProactiveAdmin360", "Logs");
        Directory.CreateDirectory(dir);
        return Path.Combine(dir, "startup-diagnostic.log");
    }

    private static void LogDiagnostic(string message)
    {
        try { File.AppendAllText(LogPath(), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + " " + message + Environment.NewLine + Environment.NewLine); }
        catch { }
    }

    private void SetActivity(string message, string color)
    {
        ActivityMessage.Text = message;
        ActivityMessage.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(color));
    }

    private void SetStatus(string text, string color)
    {
        ConnectionStatus.Text = "●  " + text;
        ConnectionStatus.Foreground = new System.Windows.Media.SolidColorBrush(
            (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(color));
    }
}