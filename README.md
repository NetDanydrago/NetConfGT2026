# Blazor en .NET 11: pequeñas mejoras, una experiencia más completa

Ejemplos de la sesión para **.NET Conf GT 2026**.

La .NET Conf GT 2026 es la edición local de la .NET Conf, el evento global con el que Microsoft y la comunidad presentan cada nueva versión de la plataforma. Durante una mañana en línea veremos qué trae .NET 11, cómo aprovecharlo en proyectos reales y qué cambia para quienes desarrollamos en C#, ASP.NET Core, .NET MAUI, Blazor y la nube.

## Demostraciones

### Blazor Web App

El proyecto [BlazorServerDemo](./BlazorServerDemo) incluye:

| Ejemplo | Descripción |
| --- | --- |
| DisplayName | Nombres de propiedades a partir de atributos. |
| BasePath | Generación de la ruta base de la aplicación. |
| Navegación | Resolución de rutas relativas a la URL actual o a la base. |
| EnvironmentView | Contenido condicionado al entorno. |
| MathML | Fórmulas matemáticas en contenido interactivo. |
| Virtualize | Elementos de altura variable y modos de anclaje. |
| Validación SSR | Validación de formularios con representación estática. |
| Validación async | Validación asincrónica de formularios. |
| TempData y sesión | Persistencia de datos entre solicitudes HTTP. |
| QuickGrid | Ordenación y paginación en la URL y selección de filas. |

### Blazor WebAssembly

El proyecto [BlazorWebAssemblyDemo](./BlazorWebAssemblyDemo) muestra un `IHostedService` que simula procesamiento en segundo plano. Cambia a **Otra página** y regresa para observar cómo continúa avanzando.

## Requisitos

- SDK de .NET 11.
- Un navegador compatible con WebAssembly.

## Ejecutar

Desde la raíz, ejecuta cada proyecto en una terminal independiente:

```shell
dotnet run --project BlazorServerDemo --launch-profile http
```

Abre [http://localhost:5044](http://localhost:5044).

```shell
dotnet run --project BlazorWebAssemblyDemo --launch-profile http
```

Abre [http://localhost:5113](http://localhost:5113).

Los ejemplos usan datos simulados y están diseñados para demostración.
