# API Financiero 💰

## Descripción
API desarrollada en C# y SQL para gestionar clientes, cuentas, movimientos y transacciones interbancarias. Incluye validaciones avanzadas como límites de montos y restricciones en el número de transacciones diarias.

## 🛠️ Tecnologías utilizadas
- **C#** <img src="https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white" width="60"/>
- **.NET** <img src="https://img.shields.io/badge/.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" width="70"/>
- **Entity Framework** <img src="https://img.shields.io/badge/Entity%20Framework-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" width="120"/>
- **SQL Server** <img src="https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge&logo=microsoft-sql-server&logoColor=white" width="100"/>
- **Swagger** <img src="https://img.shields.io/badge/Swagger-85EA2D?style=for-the-badge&logo=swagger&logoColor=black" width="80"/>
- **Postman** <img src="https://img.shields.io/badge/Postman-FF6C37?style=for-the-badge&logo=postman&logoColor=white" width="80"/>

## ⚙️ Configuración
La cadena de conexión no se guarda en el repositorio. Después de crear la base con `DataBase/BaseDatos.sql` (⚠️ el script borra la base `RetoBackend` si ya existe), configúrala desde la raíz del proyecto:

```powershell
dotnet user-secrets set "ConnectionStrings:RetoBackend" "Server=<servidor>;Database=RetoBackend;User Id=<usuario>;Password=<contraseña>;Encrypt=False" --project Solution/ApiBackend
```

Los *user secrets* solo se cargan en el entorno `Development`. En otros entornos usa la variable de entorno `ConnectionStrings__RetoBackend`.
