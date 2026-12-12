# API Financiero 💰

## Descripción
API REST desarrollada en C# y SQL Server para gestionar personas, clientes, cuentas y movimientos (retiros y depósitos), con un reporte de estado de cuenta.

Reglas principales:
- Un retiro no puede superar el saldo disponible de la cuenta.
- Los retiros de una cuenta tienen un límite diario de monto (1000 por defecto, configurable en `TblParametro`).
- El monto de un movimiento debe ser mayor a cero.
- La persona debe tener entre 19 y 74 años.

> ⚠️ Proyecto de demostración: la API no tiene autenticación ni autorización. No la expongas en un entorno productivo.

## 🛠️ Tecnologías utilizadas
- **C#** <img src="https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white" width="60"/>
- **.NET** <img src="https://img.shields.io/badge/.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" width="70"/>
- **Entity Framework** <img src="https://img.shields.io/badge/Entity%20Framework-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" width="120"/>
- **SQL Server** <img src="https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge&logo=microsoft-sql-server&logoColor=white" width="100"/>
- **Swagger** <img src="https://img.shields.io/badge/Swagger-85EA2D?style=for-the-badge&logo=swagger&logoColor=black" width="80"/>
- **Postman** <img src="https://img.shields.io/badge/Postman-FF6C37?style=for-the-badge&logo=postman&logoColor=white" width="80"/>

## 📋 Requisitos
- SDK de .NET 7 o superior.
- Runtime de ASP.NET Core 7. El proyecto apunta a `net7.0`, una versión que ya no tiene soporte.
- SQL Server.

## ⚙️ Configuración

### 1. Base de datos
Ejecuta `DataBase/BaseDatos.sql` con SQL Server Management Studio o con `sqlcmd`:

```powershell
sqlcmd -S "<servidor>" -U "<usuario>" -f 1252 -i DataBase/BaseDatos.sql
```

> ⚠️ El script borra la base `RetoBackend` si ya existe.

### 2. Cadena de conexión
No se guarda en el repositorio. Configúrala desde la raíz del proyecto:

```powershell
dotnet user-secrets set "ConnectionStrings:RetoBackend" "Server=<servidor>;Database=RetoBackend;User Id=<usuario>;Password=<contraseña>;Encrypt=False" --project Solution/ApiBackend
```

Los *user secrets* solo se cargan en el entorno `Development`. En otros entornos usa la variable de entorno `ConnectionStrings__RetoBackend`.

## ▶️ Ejecución

```powershell
dotnet run --project Solution/ApiBackend --launch-profile https
```

Swagger queda disponible en https://localhost:7224/swagger.

Si es la primera vez que usas HTTPS en local, confía en el certificado de desarrollo con `dotnet dev-certs https --trust`.

Los logs se escriben en `C:\logRetoGF`. La ruta se cambia en `Solution/LoggingBackEnd/log4net.config`.

## 🔗 Endpoints

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/personas` | Lista las personas |
| GET | `/api/personas/{id}` | Obtiene una persona |
| POST | `/api/personas` | Crea una persona |
| PUT | `/api/personas/{id}` | Actualiza una persona |
| DELETE | `/api/personas/{id}` | Elimina una persona |
| GET | `/api/clientes` | Lista los clientes |
| GET | `/api/clientes/{id}` | Obtiene un cliente |
| GET | `/api/clientes/Personas/{idPersona}` | Obtiene los clientes de una persona |
| POST | `/api/clientes` | Crea un cliente |
| PUT | `/api/clientes/{id}` | Actualiza la clave y el estado de un cliente |
| DELETE | `/api/clientes/{id}` | Elimina un cliente |
| GET | `/api/cuentas` | Lista las cuentas |
| GET | `/api/cuentas/{id}` | Obtiene una cuenta |
| GET | `/api/cuentas/CuentaByIdCliente/{idCliente}` | Obtiene las cuentas de un cliente |
| POST | `/api/cuentas` | Crea una cuenta |
| PUT | `/api/cuentas/{id}` | Actualiza una cuenta |
| DELETE | `/api/cuentas/{id}` | Elimina una cuenta |
| GET | `/api/movimientos/{id}` | Obtiene un movimiento |
| GET | `/api/movimientos/Cuentas/{idCuenta}` | Obtiene los movimientos de una cuenta |
| POST | `/api/movimientos/RealizarTransaccion` | Registra un retiro o un depósito |
| GET | `/api/reportes/clientes/{idCliente}?fechaInicio=2025-01-01&fechaFin=2025-01-31` | Estado de cuenta por rango de fechas |

Al crear o actualizar un cliente hay que enviar también los datos obligatorios de la persona. La clave del cliente nunca se devuelve en las respuestas.

### Códigos de catálogo

| Campo | Valores |
|---|---|
| `nGenero` | 1: Masculino · 2: Femenino |
| `nTipoCuenta` | 4: Ahorros · 5: Corriente |
| `nTipoMovimiento` | 6: Retiro · 7: Depósito |

### Ejemplo: registrar un retiro

```json
POST /api/movimientos/RealizarTransaccion
{
  "nIdCuenta": 1,
  "dFechaMovimiento": "2025-01-15T10:30:00",
  "nTipoMovimiento": 6,
  "nValor": 100.00,
  "lVigente": true
}
```

Los datos inválidos responden `400`. La falta de saldo y el límite diario excedido responden `200` con un mensaje que explica el rechazo.

## 🧪 Pruebas

Pruebas unitarias:

```powershell
dotnet test Solution/UnitTestBackEnd
```

La prueba de integración (`Solution/IntegrationTestBackEnd`) necesita la API en ejecución en `https://localhost:7224` y una persona con ID 1.

La colección de Postman está en `Postman/RetoBackEndGF.postman_collection.json`.
