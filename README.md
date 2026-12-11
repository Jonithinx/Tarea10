# Gestor de Usuarios (.NET MAUI)

Aplicación móvil hecha en .NET MAUI para la entrega de las Unidades 9 y 10 de Programación Móvil. Consume la API pública de JSONPlaceholder (`https://jsonplaceholder.typicode.com/users`) para listar usuarios, buscar, ver el detalle de cada uno y registrar un usuario nuevo por POST.

Además de las pantallas principales, la app revisa si hay conexión antes de hacer cada petición HTTP, escucha los cambios de red en tiempo real para mostrar un banner cuando se pierde el internet, muestra mensajes claros cuando falla el servidor o se agota el tiempo de espera con un botón para reintentar, y avisa con un Snackbar cada vez que una operación termina bien.

## Qué se usó

- .NET 10 / .NET MAUI (Android)
- `CommunityToolkit.Mvvm` para el patrón MVVM (`ObservableObject`, `RelayCommand`, mensajería)
- `CommunityToolkit.Maui` para notificaciones (`Snackbar`) y convertidores en XAML
- `HttpClient` con timeout de 10 segundos y `Microsoft.Maui.Networking.Connectivity`

## Cómo instalar y probar la app

No necesitas configurar nada ni compilar el proyecto para probarla: la aplicación ya viene lista para usar y se conecta directamente a la API pública.

1. Descarga el archivo `GestorUsuarios-v1.0-release.apk` desde la sección de **Releases** de este repositorio.
2. Ábrelo en tu teléfono Android para instalarlo (acepta instalar desde fuentes desconocidas si el sistema lo pide) y ejecútalo.

## Pruebas realizadas

Las pruebas se ejecutaron en un emulador Android (API 35) y en un teléfono físico (Pixel 10 Pro), además de depurar con puntos de interrupción en el manejo de excepciones de `UserApiService` y en el evento `ConnectivityChanged` para verificar que la interfaz se actualizara en el hilo principal sin cerrar la aplicación.

| Escenario | Qué se probó | Resultado |
| --- | --- | --- |
| Con conexión a internet | Se abrió la app con Wi-Fi activo, se cargó el listado desde `/users`, se probó la búsqueda, el detalle `/users/{id}` y el alta con `POST /users`. | Cargó los 10 usuarios, mostró el Snackbar `"Lista de usuarios actualizada"` y al crear un usuario devolvió el ID `11` con su notificación de éxito. |
| Sin conexión a internet | Se apagaron Wi-Fi y datos móviles en el emulador (`svc wifi disable` / `svc data disable`) y se intentó recargar la lista. | `ConnectivityChanged` mostró el banner rojo `"Sin conexión a internet"` arriba al instante, la petición se canceló antes de salir a red y se mostró el aviso sin que la app se cerrara. Al volver la red, el banner desapareció solo. |
| Error del servidor / tiempo de espera | Se probó apuntando a un endpoint inexistente (404) y validando el manejo de `HttpRequestException` y `TaskCanceledException` (timeout de 10 s). | Apareció la tarjeta con el mensaje `"Error del servidor (Código 404). Intenta más tarde."` y el botón `"Reintentar"`, que volvió a lanzar la última petición al presionarlo. |

## Capturas de pantalla

### Funcionamiento normal y notificación de lista actualizada
![Funcionamiento normal](screenshots/01_funcionamiento_normal.png)

### Detección sin conexión en tiempo real
![Banner sin conexión](screenshots/02_banner_sin_conexion.png)

### Manejo de error del servidor con botón Reintentar
![Error del servidor](screenshots/03_error_servidor.png)

### Notificación de éxito al crear usuario (ID: 11)
![Notificación de éxito](screenshots/04_notificacion_exito.png)

