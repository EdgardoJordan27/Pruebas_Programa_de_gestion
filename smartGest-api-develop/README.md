## smartGest-api

API en C#/.NET para la materia DWEB1, basada en ASP.NET Core (`net10.0`).  
Este repositorio contiene la solución `smartGest-api.sln` y el proyecto web principal `TrabajoCiclo3`.

### Tabla de contenidos

- **Descripción general**
- **Requisitos previos**
- **Instalación y ejecución**
- **Estructura del proyecto**
- **Normas de desarrollo**
  - **Convenciones de commits (Conventional Commits)**
  - **Flujo de trabajo del equipo**

---

### Descripción general

Este proyecto es una API web desarrollada con **ASP.NET Core** (`Microsoft.NET.Sdk.Web`, `TargetFramework: net10.0`).  
Su objetivo es servir como base para el desarrollo de funcionalidades de backend en C# dentro de la asignatura **Desarrollo Web 1 (DWEB1)**.

---

### Requisitos previos

- **.NET SDK 10 (`net10.0`)** o superior instalado  
  - Verificar instalación:

  ```bash
  dotnet --version
  ```

- **Git** instalado
- (Opcional) Un IDE como **Visual Studio**, **Rider** o **VS Code** con extensiones para C#.

---

### Instalación y ejecución

1. **Clonar el repositorio**

   ```bash
   git clone <URL_DEL_REPOSITORIO>
   cd smartGest-api
   ```

2. **Restaurar dependencias (opcional, `dotnet` lo hace al compilar/ejecutar)**

   ```bash
   dotnet restore
   ```

3. **Compilar el proyecto**

   ```bash
   dotnet build smartGest-api.sln
   ```

4. **Ejecutar la API**

   - Desde la solución:

     ```bash
     dotnet run --project TrabajoCiclo3/TrabajoCiclo3.csproj
     ```

   - O abriendo la solución en tu IDE y ejecutando el proyecto de inicio `TrabajoCiclo3`.

5. **Probar la API**

   - Normalmente la API se expondrá en una URL similar a:
     - `https://localhost:5001` o `https://localhost:7160` (puede variar según configuración).
   - Si el proyecto tiene Swagger/OpenAPI habilitado, podrás acceder a:
     - `https://localhost:<puerto>/swagger`

---

### Estructura del proyecto

Dentro de la carpeta `TrabajoCiclo3` encontrarás la estructura principal:

- `Controllers/`  
  **Controladores** de la API/MVC, donde se exponen los endpoints.

- `Core/`  
  Lógica central del dominio o servicios de negocio compartidos (puede variar según la organización final).

- `Data/`  
  Acceso a datos, contexto de base de datos, repositorios u otros elementos relacionados con la persistencia.

- `Models/`  
  Clases de modelos (Entidades, DTOs, ViewModels, etc.).

- `Services/`  
  Servicios de aplicación (inyección de dependencias, lógica que da soporte a los controladores).

- `Views/`  
  Vistas (en caso de usar MVC con vistas Razor).

- `appsettings.json` y `appsettings.Development.json`  
  Archivos de configuración de la aplicación (cadenas de conexión, parámetros, etc.).

- `Properties/`, `bin/`, `obj/`  
  Carpetas de configuración y compilación generadas por .NET.

---

### Normas de desarrollo

#### Convenciones de commits (Conventional Commits)

Se utilizan mensajes de commit siguiendo el estándar **Conventional Commits**.  
Las reglas actuales son:

- `feat`: nueva funcionalidad
- `fix`: corrección de errores
- `docs`: cambios en documentación
- `refactor`: mejora de código (sin cambios funcionales visibles)
- `test`: cambios relacionados con pruebas
- `chore`: tareas varias (configuración, scripts, cambios menores no relacionados directamente con el código de negocio)

Ejemplos:

```bash
git commit -m "feat: agregar endpoint para listar productos"
git commit -m "fix: corregir validación de email en el modelo de usuario"
git commit -m "docs: actualizar instrucciones de instalación en readme"
```

#### Flujo de trabajo del equipo

El flujo de trabajo base del equipo es el siguiente (contenido original mantenido y ampliado):

1. **Clonar repositorio**
2. **Crear rama personal desde `develop`**
   - Ejemplo de nombre de rama:
     - `feature/nombre-funcionalidad`
     - `fix/descripcion-bug`
3. **Realizar cambios** en tu rama
4. **Hacer commit** siguiendo las reglas de Conventional Commits
5. **Hacer push** de tu rama al repositorio remoto
6. **Crear Pull Request hacia `develop`**
7. **Esperar revisión** de al menos otra persona del equipo
8. **Hacer merge** a `develop` una vez aprobado

Recomendaciones adicionales:

- Mantener las ramas pequeñas y enfocadas a un único objetivo.
- Escribir código limpio y legible (nombres descriptivos, métodos cortos, separación de responsabilidades).
- Añadir o actualizar pruebas cuando se agregue nueva funcionalidad o se corrijan errores.
- Actualizar este `README.md` si se hacen cambios relevantes en la forma de instalar, ejecutar o estructurar el proyecto.

