# Implementación RBAC en SafeVault

## Descripción General

SafeVault ahora cuenta con un sistema completo de **Control de Acceso Basado en Roles (RBAC)** que permite gestionar permisos de usuarios mediante dos roles principales: **user** y **admin**.

## Roles Implementados

### 1. **user** (Usuario Regular)
- Rol por defecto para nuevos registros
- Acceso a páginas públicas (Index, Privacy)
- Acceso a páginas protegidas con autenticación (WebForm)
- **NO** tiene acceso al panel de administración

### 2. **admin** (Administrador)
- Acceso completo a todas las funcionalidades de usuario regular
- Acceso exclusivo al panel de administración
- Capacidad de gestionar usuarios (crear, eliminar, cambiar roles)
- Acceso a configuración del sistema

## Estructura de Autorización

### Páginas Públicas (Sin autenticación requerida)
- `/Index` - Página de inicio
- `/Privacy` - Política de privacidad
- `/Login` - Inicio de sesión
- `/Register` - Registro de usuarios
- `/AccessDenied` - Página de acceso denegado

### Páginas Protegidas (Requieren autenticación)
- `/WebForm` - Formulario web (requiere `[Authorize]`)

### Páginas de Administración (Solo accesibles para rol admin)
- `/Admin/Dashboard` - Panel de control administrativo
- `/Admin/Users` - Gestión de usuarios
- `/Admin/Settings` - Configuración del sistema

## Políticas de Autorización

En [Program.cs](Program.cs#L31-L38) se configuran dos políticas:

```csharp
options.AddPolicy("RequireAdminRole", policy => 
    policy.RequireRole("admin"));

options.AddPolicy("RequireUserRole", policy => 
    policy.RequireRole("user", "admin"));
```

## Autenticación con Cookies

El sistema utiliza **Cookie Authentication** con las siguientes características:

- **LoginPath**: `/Login` - Redirige aquí cuando no está autenticado
- **LogoutPath**: `/Logout` - Redirige aquí al cerrar sesión
- **AccessDeniedPath**: `/AccessDenied` - Redirige cuando no tiene permisos
- **ExpireTimeSpan**: 30 minutos de duración de sesión
- **SlidingExpiration**: Renovación automática de sesión con actividad
- **Cookie.HttpOnly**: Protección contra XSS
- **Cookie.SecurePolicy**: Solo HTTPS (Always)
- **Cookie.SameSite**: Strict para prevenir CSRF

## Claims del Usuario

Cuando un usuario inicia sesión, se crean los siguientes claims:

```csharp
- ClaimTypes.NameIdentifier: UserID
- ClaimTypes.Name: Username
- ClaimTypes.Email: Email
- ClaimTypes.Role: Role (user/admin)
```

## Migración de Base de Datos

### Script SQL para agregar columna Role

Ejecuta el siguiente script para actualizar la base de datos:

```bash
mysql -u root -p < Database/add_role_column.sql
```

Este script:
1. Agrega la columna `Role` a la tabla `Users`
2. Establece el valor por defecto como `'user'`
3. Crea un usuario administrador inicial:
   - **Username**: admin
   - **Email**: admin@safevault.com
   - **Password**: Admin123!
   - **Role**: admin

⚠️ **IMPORTANTE**: Cambia la contraseña del administrador después del primer login.

## Uso en Razor Pages

### Proteger una página con autenticación básica:
```csharp
[Authorize]
public class MiPaginaModel : PageModel
{
    // ...
}
```

### Proteger una página solo para administradores:
```csharp
[Authorize(Policy = "RequireAdminRole")]
public class PaginaAdminModel : PageModel
{
    // ...
}
```

### Permitir acceso anónimo explícitamente:
```csharp
[AllowAnonymous]
public class LoginModel : PageModel
{
    // ...
}
```

## Uso en Vistas Razor

### Verificar si el usuario está autenticado:
```razor
@if (User.Identity?.IsAuthenticated == true)
{
    <p>Usuario autenticado</p>
}
```

### Verificar el rol del usuario:
```razor
@if (User.IsInRole("admin"))
{
    <a href="/Admin/Dashboard">Panel de Administración</a>
}
```

### Obtener información del usuario:
```razor
<p>Nombre: @User.Identity.Name</p>
<p>Email: @User.FindFirst(ClaimTypes.Email)?.Value</p>
```

## Navegación Adaptativa

El menú de navegación en [_Layout.cshtml](Pages/Shared/_Layout.cshtml) se adapta según el rol:

- **Usuario no autenticado**: Ve opciones de Login y Registro
- **Usuario autenticado (role=user)**: Ve su nombre, WebForm, y Logout
- **Usuario autenticado (role=admin)**: Ve todo lo anterior + menú dropdown de Administración

## Funcionalidades del Panel de Administración

### Dashboard (`/Admin/Dashboard`)
- Estadísticas de usuarios (total, admins, usuarios regulares)
- Lista de usuarios recientes
- Accesos rápidos a gestión

### Gestión de Usuarios (`/Admin/Users`)
- Lista completa de usuarios registrados
- Cambiar rol de usuario (user ↔ admin)
- Eliminar usuarios (con protección para no auto-eliminarse)
- Visualización de información de usuario

### Configuración (`/Admin/Settings`)
- Información del sistema
- Estado de seguridad
- Consejos de seguridad

## Flujo de Autenticación

1. **Registro**: 
   - Usuario se registra en `/Register`
   - Se crea con rol `user` por defecto
   - Password hasheado con BCrypt (workFactor 12)

2. **Login**:
   - Usuario ingresa credenciales en `/Login`
   - Se validan credenciales con BCrypt
   - Se crean claims incluyendo el rol
   - Se establece cookie de autenticación
   - Redirección según rol:
     - `admin` → `/Admin/Dashboard`
     - `user` → `/Index`

3. **Acceso a Recursos**:
   - Middleware verifica autenticación
   - Middleware verifica autorización (rol)
   - Si no está autenticado → Redirige a `/Login`
   - Si no tiene permisos → Redirige a `/AccessDenied`

4. **Logout**:
   - Usuario accede a `/Logout`
   - Se elimina cookie de autenticación
   - Se limpia sesión
   - Redirige a `/Login`

## Seguridad Implementada

✅ **Autenticación Cookie-based** con expiración y renovación  
✅ **Autorización RBAC** con políticas configurables  
✅ **Hashing BCrypt** para contraseñas (workFactor 12)  
✅ **Sanitización de entradas** contra SQL Injection y XSS  
✅ **Validación de modelos** con Data Annotations  
✅ **HTTPS Only** para cookies  
✅ **HttpOnly cookies** contra XSS  
✅ **SameSite Strict** contra CSRF  
✅ **Claims-based identity** para información de usuario  

## Testing

### Probar como Usuario Regular:
1. Registrarse en `/Register` con un nuevo usuario
2. Iniciar sesión
3. Verificar acceso a `/WebForm` ✅
4. Intentar acceder a `/Admin/Dashboard` ❌ → Debe redirigir a `/AccessDenied`

### Probar como Administrador:
1. Iniciar sesión con usuario admin (credenciales en script SQL)
2. Verificar acceso a `/Admin/Dashboard` ✅
3. Verificar acceso a `/Admin/Users` ✅
4. Probar cambiar rol de un usuario
5. Probar eliminar un usuario

## Próximos Pasos (Opcional)

- Agregar roles adicionales (moderator, premium, etc.)
- Implementar audit logging para acciones administrativas
- Agregar recuperación de contraseña
- Implementar two-factor authentication (2FA)
- Agregar paginación en lista de usuarios
- Implementar búsqueda y filtros en gestión de usuarios

## Archivos Modificados/Creados

### Modificados:
- [Models/User.cs](Models/User.cs) - Agregado campo Role
- [Services/AuthService.cs](Services/AuthService.cs) - Soporte para roles
- [Program.cs](Program.cs) - Configuración de autenticación y políticas
- [Pages/Login.cshtml.cs](Pages/Login.cshtml.cs) - Claims y cookies
- [Pages/Logout.cshtml.cs](Pages/Logout.cshtml.cs) - Sign out de cookies
- [Pages/Register.cshtml.cs](Pages/Register.cshtml.cs) - AllowAnonymous
- [Pages/WebForm.cshtml.cs](Pages/WebForm.cshtml.cs) - Atributo Authorize
- [Pages/Shared/_Layout.cshtml](Pages/Shared/_Layout.cshtml) - Navegación adaptativa
- [Pages/Index.cshtml](Pages/Index.cshtml) - Información de usuario y rol

### Creados:
- [Database/add_role_column.sql](Database/add_role_column.sql) - Script de migración
- [Pages/AccessDenied.cshtml](Pages/AccessDenied.cshtml) - Página de acceso denegado
- [Pages/AccessDenied.cshtml.cs](Pages/AccessDenied.cshtml.cs)
- [Pages/Admin/Dashboard.cshtml](Pages/Admin/Dashboard.cshtml) - Panel de administración
- [Pages/Admin/Dashboard.cshtml.cs](Pages/Admin/Dashboard.cshtml.cs)
- [Pages/Admin/Users.cshtml](Pages/Admin/Users.cshtml) - Gestión de usuarios
- [Pages/Admin/Users.cshtml.cs](Pages/Admin/Users.cshtml.cs)
- [Pages/Admin/Settings.cshtml](Pages/Admin/Settings.cshtml) - Configuración
- [Pages/Admin/Settings.cshtml.cs](Pages/Admin/Settings.cshtml.cs)
- [RBAC_IMPLEMENTATION.md](RBAC_IMPLEMENTATION.md) - Esta documentación
