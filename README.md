# Sistema de Gestión de Mascotas (Pets System API) - Avance del 50%

## Descripción General
Este proyecto es una API RESTful desarrollada con ASP.NET Core 8.0 para la gestión de mascotas, sus dueños y veterinarios. Se ha completado el 50% de los requisitos establecidos por el equipo, con un enfoque en la eliminación del frontend, la implementación de funcionalidades backend robustas y la documentación clara para la continuidad del trabajo (incluyendo instrucciones para la configuración de MySQL por parte de un amigo).

## Trabajo Realizado (Detalles Completos)
Todos los pasos a continuación han sido implementados y verificados:

### 1. Eliminación Completa del Frontend
- Se han borrado todos los archivos relacionados con el frontend para mantener solo el código backend:
  - `index.html` (archivo de entrada del frontend)
  - `styles.scss` (estilos del frontend)
  - `styles.css.map` (archivo de mapeo de estilos)
- Se ha limpiado el proyecto para asegurar que no queden dependencias o referencias al frontend.

### 2. Implementación de Endpoints CRUD Completos
Se han creado y configurado controladores con endpoints CRUD (GET, POST, PUT, DELETE) para las entidades principales:
- `PetsController.cs`: Gestiona operaciones sobre mascotas (listar, obtener por ID, crear, actualizar, eliminar)
- `OwnersController.cs`: Gestiona operaciones sobre dueños de mascotas (listar, obtener por ID, crear, actualizar, eliminar)
- `VeterinariansController.cs`: Gestiona operaciones sobre veterinarios (listar, obtener por ID, crear, actualizar, eliminar)
- Todos los endpoints interactúan con la capa de servicios para separar la lógica de negocio de la manipulación de solicitudes HTTP.

### 3. Capa de Servicios (Service Layer) - Mejoras de Mantenibilidad
Se ha implementado una capa de servicios para cumplir con buenas prácticas de arquitectura:
- Interfaces definidas para cada servicio (`IPetService.cs`, `IOwnerService.cs`, `IVeterinarianService.cs`) para facilitar la inyección de dependencias y pruebas unitarias.
- Implementaciones de servicios (`PetService.cs`, `OwnerService.cs`, `VeterinarianService.cs`) que contienen la lógica de negocio y el acceso a la base de datos.
- Refactorización de controladores para inyectar y utilizar estos servicios, eliminando el acceso directo al `DbContext` y mejorando la modularidad.

### 4. Manejo Básico de Errores con Respuestas Estructuradas
- Se ha creado y registrado el middleware `ExceptionHandlingMiddleware.cs` en `Program.cs`.
- El middleware captura errores no controlados y devuelve respuestas JSON estructuradas con:
  - Código de estado HTTP adecuado (ej: 404 para recursos no encontrados, 500 para errores internos)
  - Mensaje de error general
  - Detalles del error (para depuración)
- Se ha configurado el registro de errores en los controladores y servicios para facilitar la solución de problemas.

### 5. Configuración de Swagger/OpenAPI para Documentación Interactiva
- Se ha habilitado la generación de documentación XML en `pets system.csproj` para enriquecer la documentación de Swagger.
- Se ha configurado Swagger en `Program.cs` para utilizar los comentarios XML.
- Los controladores han sido anotados con comentarios XML (`<summary>`, `<param>`, `<returns>`) para describir cada endpoint, sus parámetros y tipos de retorno.
- Swagger proporciona una interfaz interactiva para probar los endpoints sin necesidad de herramientas externas.

### 6. Configuración de Base de Datos (Delegada a un Amigo)
- La API utiliza una base de datos en memoria (`InMemory`) por defecto para facilitar el desarrollo y las pruebas sin necesidad de configurar un servidor externo.
- Las instrucciones detalladas para configurar MySQL se incluyen a continuación (para que las ejecute un amigo).

## Estructura Actualizada del Proyecto
```
pets system/
├── Controllers/
│   ├── PetsController.cs
│   ├── OwnersController.cs
│   ├── VeterinariansController.cs
│   └── WeatherForecastController.cs (ejemplo)
├── Services/
│   ├── IPetService.cs
│   ├── PetService.cs
│   ├── IOwnerService.cs
│   ├── OwnerService.cs
│   ├── IVeterinarianService.cs
│   └── VeterinarianService.cs
├── Middleware/
│   └── ExceptionHandlingMiddleware.cs
├── Models/
│   ├── Pet.cs
│   ├── Owner.cs
│   ├── Veterinarian.cs
│   └── Otros modelos (Appointment, MedicalHistory, etc.)
├── Program.cs (punto de entrada y configuración)
├── appsettings.json (configuración de base de datos)
├── pets system.csproj (dependencias y configuración del proyecto)
└── README.md (documentación actualizada)
```

## Configuración de la Base de Datos MySQL (Para Amigo)
Estos pasos deben ejecutarse por el amigo a cargo de la base de datos. La API está preparada para utilizar MySQL, pero requiere la siguiente configuración:

### Prerrequisitos
- Tener instalado y en ejecución un servidor MySQL (versión 8.0 o superior).
- Tener permisos para crear bases de datos y tablas en el servidor MySQL.
- Instalar las herramientas de Entity Framework Core globalmente (si no están instaladas):
  ```bash
  dotnet tool install --global dotnet-ef
  ```

### Pasos Paso a Paso
1. **Modificar el archivo `appsettings.json`**:
   - Abrir el archivo `c:\Users\Angel\source\repos\pets system\appsettings.json`.
   - Cambiar el proveedor de base de datos de `InMemory` a `MySQL` en la sección `Database`:
     ```json
     "Database": {
       "Provider": "MySQL"
     }
     ```
   - Actualizar la cadena de conexión en la sección `ConnectionStrings` con los datos del servidor MySQL:
     ```json
     "ConnectionStrings": {
       "DefaultConnection": "Server=TU_SERVIDOR;Port=TU_PUERTO;Database=pets_system;Uid=TU_USUARIO;Pwd=TU_CONTRASEÑA;"
     }
     ```
   - Reemplazar los valores:
     - `TU_SERVIDOR`: Dirección del servidor MySQL (ej: `localhost`)
     - `TU_PUERTO`: Puerto del servidor MySQL (ej: `3306`)
     - `TU_USUARIO`: Usuario con permisos para crear bases de datos (ej: `root`)
     - `TU_CONTRASEÑA`: Contraseña del usuario

2. **Crear y aplicar migraciones de Entity Framework Core**:
   - Abrir una terminal en la carpeta raíz del proyecto (`c:\Users\Angel\source\repos\pets system`).
   - Crear una migración inicial para generar el esquema de la base de datos:
     ```bash
     dotnet ef migrations add InitialCreate
     ```
   - Aplicar la migración para crear la base de datos y las tablas:
     ```bash
     dotnet ef database update
     ```

3. **Verificar la configuración**:
   - Ejecutar la API y probar los endpoints a través de Swagger para asegurar que se conectan correctamente a MySQL.

## Cómo Ejecutar el Proyecto (Backend)
1. **Clonar el repositorio** (si no lo tienes localmente):
   ```bash
   git clone <URL_DEL_REPOSITORIO>
   cd "pets system"
   ```
2. **Restaurar las dependencias**:
   ```bash
   dotnet restore
   ```
3. **Ejecutar la API** (utiliza la base de datos en memoria por defecto):
   ```bash
   dotnet run
   ```
4. **Acceder a Swagger UI**:
   Una vez que la API esté en ejecución, abrir la siguiente URL en el navegador:
   `http://localhost:5064/swagger`
   Desde aquí se pueden probar todos los endpoints y ver la documentación detallada.

## Próximos Pasos (Para Completar el Proyecto)
- **Generar el script SQL de la base de datos a partir de los modelos de EF Core**:
  Para generar un script SQL que represente el esquema de la base de datos a partir de los modelos de Entity Framework Core, se puede usar el siguiente comando. Este script puede ser utilizado por el encargado de la base de datos para crear la estructura en MySQL sin necesidad de ejecutar las migraciones directamente desde el proyecto.
  ```bash
  dotnet ef migrations script --output "ruta/donde/guardar/pets_system_schema.sql" --id 0 --context ApplicationDbContext
  ```
  Asegúrate de reemplazar `"ruta/donde/guardar/pets_system_schema.sql"` con la ruta y nombre de archivo deseados para el script SQL.
- Revisar y ajustar los modelos C# para cumplir con las convenciones de nombres y relaciones de MySQL.
- Exportar la base de datos MySQL a un archivo `.sql` para respaldo.
- Crear el documento PDF de avance (2-4 páginas) con:
  - Nombre del equipo y proyecto
  - Lista de endpoints implementados vs pendientes
  - Capturas de Swagger y pruebas de endpoints
  - Problemas encontrados y soluciones aplicadas
- Comprimir el script `.sql` y el documento PDF en un archivo `.zip`.
- Implementar los modelos de datos restantes (`Appointment`, `Service`, `MedicalHistory`).
- Crear controladores para las entidades restantes.
- Implementar autenticación y autorización.
- Añadir validaciones de datos más robustas en los endpoints.
