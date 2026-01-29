# Backend - Gestión de Beneficiarios

API REST desarrollada con ASP.NET Core para la gestión de beneficiarios.

## Tecnologías
- .NET 7
- C#
- SQL Server
- Stored Procedures

---

## 1 - Instalación

### Requisitos
- .NET SDK 7 o superior
- SQL Server
- Visual Studio o VS Code

### Pasos
1. Clonar el repositorio:

  git clone https://github.com/MiguelTrejo2001/gestion-beneficiarios-backend.git

2. Restaurar dependencias:

 - Abrir la terminal en la carpeta del backend.
 - Ejecutar `dotnet restore` para instalar dependencias.
 - Ejecutar `dotnet run` para levantar el servidor.

3. La API se ejecutará en:

 - http://localhost:5096/swagger/index.html

 ## 2 - Base de Datos

1. Crear la base de datos ejecutando el script:

  Ejecutar `Database/ScriptsDB.sql` en SQL Server.

2. Esto crea:

  - Tablas: DocumentoIdentidad, Beneficiario
  - Stored Procedures: CRUD completos
  - Datos de ejemplo