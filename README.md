# Sistema de Gestión de Mascotas (Pets System API)

Este proyecto es una API RESTful desarrollada con ASP.NET Core 8.0 para la gestión de un sistema de mascotas. Permite administrar información sobre dueños, mascotas, veterinarios, servicios, citas e historial médico.

## Estructura del Proyecto

*   **`Controllers/`**: Contiene los controladores de la API que manejan las solicitudes HTTP.
    *   `PetsController.cs`: Controlador de ejemplo para la gestión de mascotas.
    *   `WeatherForecastController.cs`: Controlador de ejemplo generado por la plantilla de ASP.NET Core.
*   **`Models/`**: (Aún no creada, pero se espera que contenga los modelos de datos para las entidades como `Owner`, `Pet`, `Appointment`, etc.)
    *   `Pet.cs`: Modelo de datos para la entidad Mascota.
    *   `WeatherForecast.cs`: Modelo de datos de ejemplo.
*   **`Program.cs`**: Punto de entrada de la aplicación, donde se configura el servidor web y los servicios.
*   **`pets system.csproj`**: Archivo de proyecto de .NET que define las dependencias y configuraciones del proyecto.

## Base de Datos

El diseño de la base de datos para este proyecto incluye las siguientes tablas principales y de catálogo:

*   `Owner`: Información de los dueños de mascotas.
*   `Pet`: Detalles de las mascotas, con relaciones a `Owner`, `Species` y `Breed`.
*   `Veterinarian`: Información de los veterinarios, con relación a `Specialty`.
*   `Service`: Servicios ofrecidos.
*   `Appointment`: Citas programadas, con relaciones a `Pet`, `Veterinarian` y `Service`.
*   `MedicalHistory`: Historial médico de las mascotas, con relaciones a `Pet`, `Veterinarian` y `Appointment`.
*   `Species` (Catálogo): Lista de especies de mascotas.
*   `Breed` (Catálogo): Lista de razas de mascotas, relacionadas con `Species`.
*   `Specialty` (Catálogo): Lista de especialidades veterinarias.

El script SQL para la creación de esta base de datos se proporcionará por separado.

## Cómo Ejecutar el Proyecto

1.  **Clonar el repositorio:**
    ```bash
    git clone <URL_DEL_REPOSITORIO>
    cd "pets system"
    ```
2.  **Restaurar dependencias:**
    ```bash
    dotnet restore
    ```
3.  **Ejecutar la aplicación:**
    ```bash
    dotnet run
    ```
    La aplicación se iniciará y estará disponible en `http://localhost:5064` (o el puerto configurado).

4.  **Acceder a Swagger UI:**
    Una vez que la aplicación esté en ejecución, puedes acceder a la documentación interactiva de la API en:
    `http://localhost:5064/swagger`
    Desde aquí, podrás probar los diferentes endpoints de la API.

## Próximos Pasos

*   Implementar los modelos de datos restantes (`Owner`, `Appointment`, `Veterinarian`, `Service`, `MedicalHistory`).
*   Crear controladores para las nuevas entidades.
*   Integrar una base de datos real (por ejemplo, MySQL) utilizando Entity Framework Core.
*   Implementar autenticación y autorización.
*   Añadir validaciones y manejo de errores más robusto.
