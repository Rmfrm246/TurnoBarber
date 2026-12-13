# TurnoBarber
# TurnoBarber

Aplicación móvil para reservar citas en una barbería, hecha en **.NET MAUI con C#** como proyecto final.

**Autor:** Randy Francisco · Matrícula 1-23-7282

## ¿Qué hace la app?

### Para el cliente
- Registro e inicio de sesión local con SQLite (contraseña guardada con hash SHA256)
- Reservar, editar y cancelar citas (API REST con GET, POST, PUT y DELETE)
- Ver la distancia a la barbería con el GPS y abrir el mapa
- Historial de cortes con foto tomada con la cámara (CRUD completo en SQLite)

### Para el barbero (administrador)
- Ver todas las citas de la barbería con un resumen de pendientes y completadas
- Marcar citas como completadas o cancelarlas
- Ver la lista de clientes, buscarlos, escribirles por WhatsApp o borrarlos

## Tecnologías
- .NET 10 y .NET MAUI (Android)
- Arquitectura MVVM con CommunityToolkit.Mvvm
- SQLite con sqlite-net-pcl y `SQLiteAsyncConnection`
- API REST con MockAPI
- Sensores: GPS, cámara y conectividad de red

## Estructura del proyecto
```
TurnoBarber/
├── Models/         Tablas de SQLite y modelo de la API
├── Views/          Pantallas en XAML
├── ViewModels/     Lógica de cada pantalla
├── Services/       API, sensores, autenticación y seguridad
├── Repositories/   Acceso a los datos de SQLite
└── Data/           Conexión y creación de la base de datos
```

## Base de datos
| Tabla | Relación |
|---|---|
| Usuarios | Un usuario tiene muchos cortes |
| Barberos | Un barbero tiene muchos cortes |
| Servicios | Un servicio tiene muchos cortes |
| HistorialCortes | Guarda UsuarioId, BarberoId y ServicioId |

## Cómo correrlo
1. Abrir `TurnoBarber.slnx` en Visual Studio 2026 con la carga de trabajo de .NET MAUI.
2. Restaurar los paquetes NuGet.
3. Seleccionar un emulador de Android y ejecutar.

## Cuenta del barbero
- Correo: `admin@turnobarber.com`
- Contraseña: `barbero123`

## APK
Compilar en modo Debug:
```
dotnet build -f net10.0-android -c Debug
```
El APK firmado queda en `bin/Debug/net10.0-android/com.randy.turnobarber-Signed.apk`
