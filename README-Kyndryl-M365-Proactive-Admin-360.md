# Kyndryl M365 Proactive Admin 360 — v0.2.0

Autor: Christian Yalmar Grima Rodriguez  
Ámbito: tenant SCA exclusivamente.

## Antes de conectar: registrar una aplicación Entra ID
La aplicación no puede autenticarse hasta que se configure un registro de aplicación propio en el tenant SCA.

1. Entra en Microsoft Entra admin center > App registrations > New registration.
2. Nombre: Kyndryl M365 Proactive Admin 360.
3. Supported account types: Accounts in this organizational directory only (single tenant).
4. En Authentication, añade plataforma Mobile and desktop applications y redirect URI: http://localhost.
5. Habilita Allow public client flows si el portal lo requiere.
6. En API permissions > Microsoft Graph > Delegated permissions, añade:
   - User.Read
   - Organization.Read.All
   - User.Read.All
   - ServiceHealth.Read.All
   - Sites.Read.All
   - Reports.Read.All
   - AuditLog.Read.All
7. Solicita el consentimiento del administrador para los permisos que lo requieran según las políticas SCA.
8. Copia Application (client) ID y pégalo en la aplicación. El Tenant ID está fijado en el código y no se puede cambiar desde la interfaz.

## Funciones conectadas en esta versión
- Inicio de sesión interactivo MSAL, autoridad tenant-specific y comprobación estricta del tenant ID devuelto.
- Consulta de identidad del usuario y organización autenticados.
- Salud de servicios Microsoft 365.
- Usuarios de Entra ID (primeros 50).
- Sitios SharePoint (búsqueda).
- Inventario de SKU/licencias.
- Auditoría de directorio (últimos 25 registros).
- Navegación real entre módulos y salida de errores Graph con código y mensaje.

## Límites conocidos de v0.2.0
- Exchange Online PowerShell y diagnóstico de buzones individuales todavía no están integrados.
- Teams Call Records requiere permiso adicional CallRecords.Read.All y no se consulta en esta versión.
- El módulo de automatizaciones es informativo; no ejecuta cambios.
- Los permisos solicitados son delegados y de lectura; no hay acciones de escritura.
- Algunos endpoints requieren consentimiento administrativo y roles adecuados. Los errores se muestran en pantalla; no se simulan datos.

## Privacidad
Se guarda únicamente el Client ID en %APPDATA%\\Kyndryl\\M365ProactiveAdmin360\\settings.json. No se guardan contraseñas, secretos ni tokens. Los tokens permanecen en la caché en memoria de MSAL.
