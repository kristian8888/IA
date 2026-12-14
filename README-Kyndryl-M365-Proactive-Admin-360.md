# Kyndryl M365 Proactive Admin 360

**Autor:** Christian Yalmar Grima Rodriguez  
**Ámbito:** Tenant SCA de SegurCaixa Adeslas exclusivamente.  
**Versión:** 0.1.0  
**Plataforma:** Windows 10/11, WPF, .NET 8.

## Compilación del EXE
El workflow **Build Windows EXE** compila un ejecutable Windows x64 autocontenido mediante GitHub Actions.

1. Abrir la pestaña **Actions** del repositorio.
2. Seleccionar **Build Windows EXE**.
3. Pulsar **Run workflow**.
4. Esperar a que termine correctamente.
5. Descargar el artefacto **Kyndryl-M365-Proactive-Admin-360-win-x64**.

## Estado funcional
Esta versión contiene la estructura visual inicial. Todavía no consulta el tenant ni ejecuta operaciones administrativas. La integración con Entra ID, Microsoft Graph, Exchange Online y los módulos de monitorización se implementará en fases posteriores.

## Seguridad
No introducir contraseñas, secretos, certificados privados ni identificadores sensibles del tenant en el repositorio. La futura conexión utilizará autenticación segura, permisos mínimos, separación lectura/escritura y confirmación de cambios.

La identidad visual es una propuesta de interfaz; el uso de marcas y logotipos oficiales debe respetar las directrices corporativas y autorizaciones aplicables.