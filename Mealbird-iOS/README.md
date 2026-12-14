# Mealbird para iOS

Aplicación iOS nativa en SwiftUI, independiente de mealbird.app y sin registro.

Incluye perfil nutricional local, estimación de calorías y macronutrientes, menú semanal de ejemplo, lista de compra con estado local y créditos "Hecha por Christian".

## Compilar
GitHub Actions ejecuta XcodeGen y Xcode sobre macOS para crear una app de simulador iOS.

El artefacto `Mealbird-iOS-Simulator` es para simulador, no se puede instalar directamente en un iPhone físico.

## Instalar en iPhone
Para generar un IPA instalable y distribuirlo mediante TestFlight o Ad Hoc se necesita firma con certificado y provisioning profile de Apple Developer. No se incluyen credenciales en este repositorio.

Los datos del perfil y de la lista se guardan localmente en el iPhone. No se implementa sincronización ni cuenta de usuario.

Los cálculos nutricionales son orientativos y el menú es una base de ejemplo, no un plan clínico.
