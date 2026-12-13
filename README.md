# Gestor de Incidencias
**Nombre:** Leany Lizeth Hernández Martínez – 123630142
**Clase:** Programación para Dispositivos Móviles I – UCENM

Aplicación Android para iniciar sesión y gestionar incidencias a través de una API REST propia en C# con ASP.NET Core. Los datos son ficticios.

Cada incidencia tiene **identificador**, **título**, **descripción** y **estado** (`Abierta` o `Resuelta`).

```
gestor-incidencias/
├── api/        API REST en ASP.NET Core 8 (arquitectura limpia en 4 capas)
├── android/    App Android en Kotlin con Retrofit
└── README.md
```

---

## 1. Arquitectura de la API

La API está dividida en cuatro proyectos. Cada capa solo depende de las capas internas:

```
Presentación (Api) ──► Aplicación ──► Dominio
        │                   ▲
        └──► Infraestructura ┘
```

| Capa | Proyecto | Responsabilidad |
| --- | --- | --- |
| **Dominio** | `GestorIncidencias.Domain` | Entidades `Incidencia` y `Usuario`, enum `EstadoIncidencia` y reglas del negocio (título y descripción obligatorios, estado válido). No depende de nada. |
| **Aplicación** | `GestorIncidencias.Application` | Casos de uso (`AuthService`, `IncidenciaService`), DTOs y **contratos** (`IIncidenciaRepository`, `IUsuarioRepository`, `IPasswordHasher`, `ITokenService`). Solo depende del Dominio y no conoce HTTP ni la base de datos. |
| **Infraestructura** | `GestorIncidencias.Infrastructure` | Implementa los contratos: persistencia en **SQLite con Entity Framework Core**, hash de contraseñas con PBKDF2 y emisión de JWT. |
| **Presentación** | `GestorIncidencias.Api` | Controladores (endpoints), configuración de autenticación JWT Bearer, validación y traducción de resultados a códigos HTTP. |

Además, `tests/GestorIncidencias.Tests` tiene pruebas de integración que verifican el login, el CRUD, los códigos HTTP y que una petición sin token recibe **401**.

### Endpoints

| Método | Ruta | Protegido | Respuestas |
| --- | --- | --- | --- |
| `POST` | `/api/auth/login` | No | 200 (token), 400 (faltan datos), 401 (credenciales incorrectas) |
| `GET` | `/api/incidencias` | Sí | 200, 401 |
| `GET` | `/api/incidencias/{id}` | Sí | 200, 401, 404 |
| `POST` | `/api/incidencias` | Sí | 201, 400, 401 |
| `PUT` | `/api/incidencias/{id}` | Sí | 200, 400, 401, 404 |
| `PATCH` | `/api/incidencias/{id}/estado` | Sí | 200, 400, 401, 404 |
| `DELETE` | `/api/incidencias/{id}` | Sí | 204, 401, 404 |

- Todo se envía y se recibe en **JSON**. El estado viaja como texto: `"Abierta"` o `"Resuelta"`.
- El **título** y la **descripción** son obligatorios (máximo 100 y 1000 caracteres). Si faltan, la API responde **400** con este formato:

```json
{
  "mensaje": "Datos no válidos.",
  "errores": { "titulo": ["El título es obligatorio."] }
}
```

---

## 2. Requisitos

| Herramienta | Versión |
| --- | --- |
| .NET SDK | 8.0 |
| Android Studio | Koala (2024.1.1) o más reciente |
| JDK | 17 (viene incluido en Android Studio) |
| Emulador o teléfono Android | Android 7.0 (API 24) o superior |

---

## 3. Compilar y ejecutar la API

```bash
cd api
dotnet restore
dotnet build
dotnet run --project src/GestorIncidencias.Api
```

La API queda escuchando en **http://localhost:5080** (y en todas las interfaces de red de la PC, para que la alcance un teléfono físico).

- Swagger para probarla desde el navegador: **http://localhost:5080/swagger**
- Al iniciar, crea sola el archivo `incidencias.db` (SQLite), la cuenta de prueba y tres incidencias ficticias.

### Clave del JWT (no se sube al repositorio)

La clave para firmar los tokens **no está en el código ni en `appsettings.json`**. Para fijarla, usa *user-secrets* (mínimo 32 caracteres):

```bash
cd api
dotnet user-secrets set "Jwt:Key" "una-clave-larga-de-al-menos-32-caracteres" --project src/GestorIncidencias.Api
```

También se puede usar la variable de entorno `Jwt__Key`. Si no se configura, la API genera una clave temporal al arrancar: funciona igual, pero los tokens dejan de servir cuando se reinicia la API.

### Ejecutar las pruebas

```bash
cd api
dotnet test
```

---

## 4. Cuenta de prueba

La API crea la cuenta automáticamente al iniciar, si todavía no existe. La contraseña se guarda con hash (PBKDF2), nunca en texto plano.

| Usuario | Contraseña (ficticia) |
| --- | --- |
| `demo` | `Demo123*` |

Para crearla con otros datos, configúralos **antes de la primera ejecución** con user-secrets:

```bash
cd api
dotnet user-secrets set "CuentaPrueba:Usuario" "profesor" --project src/GestorIncidencias.Api
dotnet user-secrets set "CuentaPrueba:Password" "OtraClave123" --project src/GestorIncidencias.Api
```

Si la base ya existía, borra `src/GestorIncidencias.Api/incidencias.db` y vuelve a ejecutar la API para que se cree la cuenta nueva.

---

## 5. Compilar y ejecutar la app Android

1. Abre la carpeta `android/` en Android Studio (**File → Open**).
2. Espera a que termine la sincronización de Gradle.
3. Enciende la API (paso 3).
4. Elige un emulador o un teléfono y presiona **Run ▶**.

También se puede compilar desde la terminal:

```bash
cd android
./gradlew assembleDebug        # En Windows: gradlew.bat assembleDebug
```

### Configurar la URL de la API

| Dónde corre la app | URL |
| --- | --- |
| Emulador de Android Studio | `http://10.0.2.2:5080/` (valor por defecto) |
| Teléfono físico | `http://IP-DE-TU-PC:5080/` |

En el emulador, `10.0.2.2` apunta al `localhost` de tu computadora, así que no hay que configurar nada.

Para un **teléfono físico**:

1. Conecta el teléfono y la PC a la **misma red Wi-Fi**.
2. Busca la IP de la PC: en Windows con `ipconfig` (Dirección IPv4), en macOS/Linux con `ifconfig` o `ip a`. Por ejemplo, `192.168.1.50`.
3. Permite el puerto 5080 en el firewall de Windows si lo pide.
4. Cambia la URL de una de estas dos formas:
   - **Sin recompilar:** en la pantalla de inicio de sesión toca **Cambiar servidor** y escribe `http://192.168.1.50:5080/`.
   - **Al compilar:** agrega esta línea en `android/local.properties` (ese archivo no se sube a GitHub):

     ```properties
     api.base.url=http://192.168.1.50:5080/
     ```

La app usa HTTP sin cifrar porque la API de pruebas corre en la red local. Eso está permitido en `res/xml/network_security_config.xml`; en producción se usaría HTTPS.

---

## 6. Verificar el flujo completo

### Desde la terminal (curl)

En Windows usa `curl.exe` en PowerShell, o Git Bash.

**1. Sin token → 401**

```bash
curl -i http://localhost:5080/api/incidencias
```

Respuesta esperada: `HTTP/1.1 401 Unauthorized` con `{"mensaje":"Falta el token de acceso (Authorization: Bearer <token>)."}`.

**2. Login → 200 con token**

```bash
curl -i -X POST http://localhost:5080/api/auth/login -H "Content-Type: application/json" -d "{\"usuario\":\"demo\",\"password\":\"Demo123*\"}"
```

Copia el valor de `token` de la respuesta.

**3. Usar el token → 200**

```bash
curl -i http://localhost:5080/api/incidencias -H "Authorization: Bearer PEGA_AQUI_EL_TOKEN"
```

**4. Crear sin título → 400; crear bien → 201**

```bash
curl -i -X POST http://localhost:5080/api/incidencias -H "Authorization: Bearer PEGA_AQUI_EL_TOKEN" -H "Content-Type: application/json" -d "{\"titulo\":\"\",\"descripcion\":\"Algo\"}"
curl -i -X POST http://localhost:5080/api/incidencias -H "Authorization: Bearer PEGA_AQUI_EL_TOKEN" -H "Content-Type: application/json" -d "{\"titulo\":\"Monitor parpadea\",\"descripcion\":\"El monitor de recepción parpadea.\"}"
```

**5. Cambiar estado → 200, eliminar → 204, buscar la eliminada → 404**

```bash
curl -i -X PATCH http://localhost:5080/api/incidencias/1/estado -H "Authorization: Bearer PEGA_AQUI_EL_TOKEN" -H "Content-Type: application/json" -d "{\"estado\":\"Resuelta\"}"
curl -i -X DELETE http://localhost:5080/api/incidencias/1 -H "Authorization: Bearer PEGA_AQUI_EL_TOKEN"
curl -i http://localhost:5080/api/incidencias/1 -H "Authorization: Bearer PEGA_AQUI_EL_TOKEN"
```

Las mismas pruebas están listas en `api/src/GestorIncidencias.Api/GestorIncidencias.Api.http`, que se puede ejecutar desde Visual Studio, Rider o VS Code con la extensión REST Client.

### Desde la app

1. Abre la app: aparece el **inicio de sesión**. Toca *Iniciar sesión* con los campos vacíos para ver la validación.
2. Escribe una contraseña incorrecta: aparece *Usuario o contraseña incorrectos*.
3. Inicia sesión con `demo` / `Demo123*`: aparece el **listado** con las incidencias ficticias, mientras carga se ve *Cargando incidencias…*.
4. Toca **+**, deja el título vacío y guarda para ver la validación. Luego llénalo y guarda: la incidencia aparece en la lista como **Abierta**.
5. Toca una incidencia para **editarla**: cambia el texto o el estado y guarda.
6. Usa **Resolver** / **Reabrir** para cambiar el estado desde la lista.
7. Toca **Eliminar**: la app pide confirmación antes de borrar.
8. **Error de conexión:** detén la API y desliza la lista hacia abajo. Aparece *No se pudo conectar con la API* con el botón *Reintentar*.
9. **Sesión inválida o expirada:** reinicia la API sin `Jwt:Key` configurada (la clave cambia) o espera a que venza el token. La siguiente acción lleva al login con el mensaje *La sesión expiró* o *Token inválido*. Para probarlo rápido, cambia `Jwt:MinutosExpiracion` a `1` en `appsettings.json`.

---

## 7. Seguridad: cómo funciona el JWT en este proyecto

1. La app envía usuario y contraseña a `POST /api/auth/login`.
2. La API busca el usuario, compara la contraseña con su hash PBKDF2 y, si coincide, emite un **JWT firmado con HS256** que vence a los 60 minutos (`Jwt:MinutosExpiracion`).
3. La app guarda el token y lo envía en cada petición con el encabezado `Authorization: Bearer <token>`. Esto lo hace un interceptor de OkHttp.
4. La API valida firma, emisor, audiencia y fecha de vencimiento (sin margen de tolerancia). Si el token falta, es inválido o venció, responde **401** y la app regresa al inicio de sesión.

## 8. Diferencia entre JWT y OAuth 2.0

Son cosas de distinto tipo que suelen usarse juntas:

| | **JWT (JSON Web Token)** | **OAuth 2.0** |
| --- | --- | --- |
| **Qué es** | Un **formato de token**: un JSON con datos (claims) como usuario y vencimiento, firmado digitalmente. Se escribe como `encabezado.cuerpo.firma`. | Un **marco de autorización**: un protocolo que define cómo una aplicación obtiene permiso para acceder a recursos en nombre de un usuario. |
| **Qué resuelve** | Transportar la identidad y los permisos de forma compacta y verificable. El servidor no necesita guardar sesiones: le basta con revisar la firma. | Delegar acceso sin compartir la contraseña. Por ejemplo, "Iniciar sesión con Google" o permitir que una app lea tu calendario. |
| **Participantes** | Quien emite el token y quien lo valida. | Cuatro roles: dueño del recurso (usuario), cliente (app), servidor de autorización y servidor de recursos (API). |
| **Cómo se usa** | Se envía en el encabezado `Authorization: Bearer`. | Define *flujos* para obtener tokens: Authorization Code (con PKCE para apps móviles), Client Credentials, Refresh Token, etc. |
| **Relación** | Puede ser el formato del token de acceso de OAuth 2.0, pero también se usa sin OAuth. | No obliga a usar JWT: el token de acceso puede ser JWT o un valor opaco. |

**En este proyecto** se usa **JWT sin OAuth 2.0**: la propia API verifica las credenciales y emite el token, porque la app y la API son del mismo dueño y no hay terceros a quienes delegar permisos. Se usaría OAuth 2.0 (normalmente con OpenID Connect para la identidad) si se quisiera iniciar sesión con una cuenta de Google o Microsoft, o si otras aplicaciones necesitaran acceso limitado a la API en nombre de los usuarios.

---

## 9. Qué no se sube al repositorio

El `.gitignore` excluye la base `*.db`, `local.properties`, `appsettings.Development.json`, archivos `.env`, keystores y carpetas de compilación. La clave del JWT se configura con user-secrets o una variable de entorno. La contraseña `Demo123*` es ficticia y solo sirve para pruebas locales.
