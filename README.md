# Sistema de Gestion de Tramites Municipales (Bolivia)

Este es un sistema backend monolítico de alto rendimiento diseñado bajo principios de arquitectura limpia, codigo mantenible y separacion estricta de responsabilidades utilizando el ecosistema de .NET 10.

## 🚀 Tecnologías y Herramientas utilizadas
*   **Backend Framework**: .NET 10 (C#) ASP.NET Core Web API
*   **Acceso a Datos**: Entity Framework Core
*   **Base de Datos**: Microsoft SQL Server
*   **Validación**: FluentValidation
*   **Pruebas Automatizadas**: xUnit, Moq, EF Core InMemory
*   **Documentación y Client Testing**: Archivo Nativo `.http` integrado (Visual Studio) / OpenAPI 3.0

---

## 🏛️ Arquitectura y Buenas Prácticas Aplicadas

El proyecto está organizado mediante una arquitectura monolítica:

*   **Domain**: Contiene las entidades puras del negocio (`Solicitud`) y los enumeradores (`TramiteTipo`, `TramiteEstado`, `TramitePrioridad`), libre de dependencias externas.
*   **Infrastructure**: Implementa el acceso a datos. Se aplica el **Repository Pattern** para desacoplar el ORM de la aplicación y se configura un **Filtro Global** en el `DbContext` para automatizar el **Borrado Lógico**.
*   **Application**: Contiene los DTOs de entrada/salida y las reglas de negocio aisladas. Aquí reside el **Servicio** de la aplicación y las reglas estrictas de la **Máquina de Estados**.
*   **Web / Controllers**: Los controladores encargados únicamente de recibir peticiones HTTP, gatillar la validación explícita con FluentValidation y delegar el trabajo a la capa de servicios.

### 🛡️ Robustez Técnica Incorporada
1.  **Máquina de Estados de Negocio**: Se diseñaron transiciones estrictas para evitar que los trámites alteren su flujo lógico:
    *   `Registrado` ──> Solo puede pasar a `EnRevision` o `Rechazado`.
    *   `EnRevision` ──> Solo puede pasar a `EnProceso`.
    *   `EnProceso` ──> Solo puede pasar a `Resuelto` o `Rechazado`.
    *   Los estados `Resuelto` y `Rechazado` son **finales** y quedan bloqueados ante modificaciones.
2.  **Manejo Global de Errores**: Implementación de un `ExceptionMiddleware` que captura excepciones no controladas en el servidor, registra el incidente con `ILogger` y retorna un JSON unificado y seguro al cliente.
3.  **Paginación Nativa**: El endpoint de consulta masiva implementa paginación por parámetros `page` y `size` calculada directamente desde la base de datos para optimizar el rendimiento.

---

## 🧪 Cobertura de Pruebas (xUnit)
El proyecto cuenta con una suite de pruebas estructurada y automatizada:
*   **Pruebas Unitarias (`Unit/Application`)**: Evalúan de forma aislada las reglas de negocio de la máquina de estados simulando la persistencia mediante `Moq`.
*   **Pruebas de Integración (`Integration/Infrastructure`)**: Verifican que la base de datos, las consultas paginadas y el filtro global de borrado lógico interactúen correctamente utilizando un proveedor de base de datos en memoria (`InMemory`).

---

## 🛠️ Instrucciones de Instalación y Configuración

### Requisitos Previos
*   SDK de .NET 8.0 instalado.
*   Instancia de Microsoft SQL Server corriendo localmente.

### Pasos para Ejecutar el Proyecto
1.  **Clonar el repositorio**:
    ```bash
    git clone <URL_DE_TU_REPOSITORIO_GITHUB>
    cd Pruebas-Municipios
    ```
2.  **Configurar la base de datos**: Abre el archivo `appsettings.json` en `TramitesMunicipales.API` y ajusta la cadena de conexión `DefaultConnection` con tus credenciales locales de SQL Server si es necesario.
3.  **Ejecutar las Migraciones**: Abre la *Consola del Administrador de Paquetes* en Visual Studio y ejecuta:
    ```powershell
    Update-Database
    ```
    *(Esto creará la base de datos `TramitesMunicipalesDb`, las tablas y los índices correspondientes de forma automática).*
4.  **Iniciar la Aplicación**: Presiona `F5` o el botón "Play" en Visual Studio bajo el perfil HTTP (`http://localhost:5297`).
5.  **Correr las Pruebas**: Abre el *Explorador de Pruebas* en Visual Studio y haz clic en **Ejecutar todas las pruebas**.

---

## 📄 Colección de Pruebas Integrada (Reemplazo de Postman)

Para documentar y probar la API de forma ágil sin requerir software externo, se ha incluido el archivo nativo **`TramitesMunicipales.API.http`** en la raíz del proyecto. 

### Cómo utilizarlo en Visual Studio:
1.  Asegúrese de que el proyecto backend esté en ejecución.
2.  Abra el archivo `TramitesMunicipales.API.http` dentro de Visual Studio.
3.  Haga clic sobre el enlace flotante **"Send Request"** que aparece arriba de cada endpoint para enviar peticiones en tiempo real.
4.  La suite incluye escenarios preparados para:
    *   `POST /api/solicitudes` - Registro exitoso con validación de FluentValidation.
    *   `GET /api/solicitudes` - Listado masivo con paginación nativa.
    *   `PUT /api/solicitudes/{id}` - Transición válida de estados (`Registrado` a `EnRevision`).
    *   `PUT /api/solicitudes/{id}` - **Escenario de Fallo controlado (400)** rompiendo la máquina de estados.
    *   `DELETE /api/solicitudes/{id}` - Ejecución y verificación del borrado lógico.
