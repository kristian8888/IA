# Mealbird para Android

Aplicación Android nativa e independiente. No abre ni necesita Mealbird.app y no requiere registro, correo ni contraseña.

## Funciones incluidas
- Perfil nutricional local: edad, altura, peso, sexo usado por la fórmula, actividad y objetivo.
- Estimación de metabolismo basal, gasto diario, calorías y distribución de macronutrientes.
- Menú semanal de ejemplo con desayuno, comida y cena y objetivos energéticos por comida.
- Lista de compra con elementos marcables y estado guardado localmente.
- Presupuesto semanal configurable.
- Créditos visibles: **Hecha por Christian**.

## Privacidad
Los datos del perfil y las marcas de la lista se guardan en SharedPreferences del dispositivo. La aplicación no solicita registro ni permisos de Internet. No sincroniza datos entre dispositivos.

## Compilar APK
1. Abre Actions en el repositorio.
2. Ejecuta **Build Mealbird APK**.
3. Descarga el artefacto **Mealbird-debug-apk**.
4. Extrae el ZIP para obtener `app-debug.apk`.

## Detalles técnicos
- Nombre: Mealbird
- Application ID: `com.christiangrima.mealbird`
- Android mínimo: 8.0 (API 26)
- Android SDK: 35
- Java: 17

## Créditos
Hecha por Christian.

Los cálculos nutricionales son estimaciones orientativas, no una indicación médica. El menú es una base de ejemplo y no sustituye una planificación profesional ni comprueba automáticamente alérgenos.
