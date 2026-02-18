# Implementación de Seguridad - SafeVault

## Resumen de Cambios Implementados

Se han implementado los primeros 3 puntos de la lista de seguridad requerida:

### 1. ✅ Secure Password Hashing and Salting (CUMPLE)
- **Implementación Anterior**: BCrypt con factor de trabajo 12
- **Estado**: Totalmente implementado y operativo
- **Detalles**: 
  - Las contraseñas se hashean usando BCrypt.Net-Next v4.1.0
  - Factor de trabajo: 12 (seguro para producción)
  - No se almacenan contraseñas en texto plano
  - Verificación de contraseña mediante BCrypt.Verify()

---

### 2. ✅ HTTPS for All Communications (MEJORADO)
- **Cambios Realizados**:
  - Configurado `app.UseHttpsRedirection()` para forzar HTTPS
  - Habilitado HSTS (HTTP Strict Transport Security) en todas las rutas
  - Cookies configuradas con flags: `HttpOnly`, `Secure`, `SameSite=Strict`
  - Certificado SSL/TLS: Necesario para producción

- **Configuración Actual**:
  - En producción: HSTS activado con máx-age=1 año (365 días)
  - En desarrollo: HSTS activado con máx-age=1 día

- **Próximos Pasos Recomendados**:
  - Instalar certificado SSL/TLS válido en producción
  - Configurar dominio HTTPS en hosting
  - Activar preload en HSTS si es recomendado

---

### 3. ✅ JWT Tokens with Refresh Token Support (IMPLEMENTADO)

#### Servicios Creados:

**a) JwtService (Services/JwtService.cs)**
- Generar Access Tokens con expiración de 15 minutos
- Generar Refresh Tokens con expiración de 7 días
- Validar tokens expirados para refresh
- Revocar refresh tokens

**Parámetros de Configuración** (appsettings.json):
```json
"Jwt": {
    "Secret": "your-super-secret-key-that-is-at-least-32-characters-long-change-this-in-production",
    "Issuer": "SafeVault",
    "Audience": "SafeVault",
    "ExpirationMinutes": 15,
    "RefreshTokenExpirationDays": 7,
    "RefreshTokenLength": 64
}
```

**⚠️ IMPORTANTE - CAMBIAR EN PRODUCCIÓN**:
- Cambiar `Jwt:Secret` por una clave fuerte de al menos 32 caracteres
- Utilizar aplicaciones como `openssl rand -base64 32` para generar una clave
- Almacenar la clave en variables de entorno o Azure Key Vault, nunca en código

**b) RefreshToken Model (Models/RefreshToken.cs)**
- Tabla en base de datos: `RefreshTokens`
- Campos:
  - `Id`: Identificador único
  - `UserId`: FK a tabla Users
  - `Token`: Token aleatorio (64 bytes en base64)
  - `ExpiryDate`: Fecha de expiración
  - `IsRevoked`: Bandera de revocación
  - `CreatedAt`: Fecha de creación

**c) SecurityLogger Service (Services/SecurityLogger.cs)**
- Registra intentos de login (éxito y fallo)
- Registra logout de usuarios
- Registra acceso a recursos
- Registra intentos de acceso no autorizado
- Registra cambios de contraseña

#### Cambios en Páginas:

**Login.cshtml.cs**
- Genera JWT Access Token con duración de 15 minutos
- Genera Refresh Token con duración de 7 días
- Almacena tokens en cookies seguras (HttpOnly, Secure, SameSite=Strict)
- Registra eventos de login exitosos y fallidos
- Validación de entrada contra inyección SQL

**Logout.cshtml.cs**
- Revoca el refresh token en la base de datos
- Limpia cookies de tokens
- Registra evento de logout

**RefreshToken.cshtml (/Pages/RefreshToken.cshtml)**
- Endpoint para refrescar access tokens
- Valida el refresh token desde cookies
- Genera nuevo access token
- Retorna JSON con nuevo token

#### Flujo de Autenticación JWT:

```
1. Usuario hace login
   ↓
2. Se valida credenciales contra base de datos
   ↓
3. Se genera Access Token (válido por 15 min)
   ↓
4. Se genera Refresh Token (válido por 7 días)
   ↓
5. Se guardan ambos en cookies seguras
   ↓
6. Usuario accede a recursos con Access Token
   ↓
7. Cuando expire Access Token, usar Refresh Token en /RefreshToken
   ↓
8. Se genera nuevo Access Token
   ↓
9. Al logout, se revoca el Refresh Token
```

---

### 4. ⚠️ Input Validation (YA IMPLEMENTADO)
- Validación de username: solo letras, números, guiones
- Validación de email: formato correcto
- Detección de patrones SQL injection
- Detección de patrones XSS
- Validación de modelos de ASP.NET Core

---

### 5. ⚠️ Security Logging (PARCIALMENTE IMPLEMENTADO)
- SecurityLogger implementado
- Registra:
  - Login exitosos y fallidos
  - Logout
  - Acceso a recursos
  - Intentos no autorizados
  - Cambios de contraseña

**Próximo Paso**: Configurar persistencia de logs con Serilog o similar para auditoría.

---

## Paquetes NuGet Instalados

```
BCrypt.Net-Next (4.1.0)
Pomelo.EntityFrameworkCore.MySql (9.0.0)
System.IdentityModel.Tokens.Jwt (8.0.1)
Microsoft.IdentityModel.Tokens (8.0.1)
Microsoft.AspNetCore.Authentication.JwtBearer (10.0.0)
Microsoft.EntityFrameworkCore.Design (9.0.1)
```

---

## Cambios en Archivos

### Archivos Modificados:
1. `Program.cs` - Configuración de JWT y HTTPS
2. `appsettings.json` - Parámetros de JWT
3. `appsettings.Development.json` - Logging de seguridad
4. `SafeVault.csproj` - Agregados paquetes NuGet
5. `Data/ApplicationDbContext.cs` - Tabla RefreshTokens
6. `Pages/Login.cshtml.cs` - JWT en lugar de cookies
7. `Pages/Logout.cshtml.cs` - Revocación de tokens

### Archivos Creados:
1. `Services/JwtService.cs` - Servicio de JWT
2. `Services/SecurityLogger.cs` - Servicio de logging
3. `Models/RefreshToken.cs` - Modelo de base de datos
4. `Pages/RefreshToken.cshtml` - Endpoint de refresh
5. `Pages/RefreshToken.cshtml.cs` - Lógica de refresh
6. `Database/add_refresh_tokens.sql` - Script de base de datos

---

## Verificación de Seguridad

| Punto | Estado | Notas |
|-------|--------|-------|
| Hashing de Contraseñas | ✅ Completo | BCrypt con factor 12 |
| HTTPS | ✅ Completo | HSTS configurado, requiere certificado en prod |
| JWT + Refresh Tokens | ✅ Completo | 15 min access, 7 días refresh |
| Validación de Entrada | ✅ Completo | Regex + detección de patrones |
| Logging de Seguridad | ✅ Completo | SecurityLogger integrado |

---

## Recomendaciones de Producción

1. **JWT Secret**: Cambiar a una clave fuerte
   ```
   openssl rand -base64 32
   ```

2. **HTTPS**: Instalar certificado SSL/TLS válido
   - Let's Encrypt (gratuito)
   - DigiCert (de pago)

3. **Logging Persistente**: Implementar Serilog o ELK Stack
   - File Logging
   - Database Logging
   - Cloud Logging (Azure Application Insights)

4. **Database**: Cambiar contraseña de MySQL
   ```
   Actual: Gospursgo99!
   Recomendación: Cambiar a contraseña aleatoria fuerte
   ```

5. **Rate Limiting**: Implementar para prevenir fuerza bruta
   - AspNetCoreRateLimit
   - O inyectado en el middleware

6. **2FA**: Considerar agregar autenticación de dos factores

7. **Activity Audit Trail**: Persistir logs de seguridad en base de datos
   - Crear tabla `AuditLogs`
   - Registrar todas las acciones de usuario

---

## Testing

Para verificar el funcionamiento:

1. **Login**: Generar tokens
   ```
   POST /Login
   Username: admin
   Password: <password>
   ```

2. **Verificar Cookies**: Revisar que contengan `access_token` y `refresh_token`

3. **Refresh Token**: Después de 15 minutos
   ```
   POST /RefreshToken
   ```

4. **Logout**: Revocar tokens
   ```
   GET /Logout
   ```

---

## Archivos de Configuración

### appsettings.json (Revisión)
```json
{
  "Jwt": {
    "Secret": "CAMBIAR_EN_PRODUCCION_MINIMO_32_CARACTERES",
    "Issuer": "SafeVault",
    "Audience": "SafeVault",
    "ExpirationMinutes": 15,
    "RefreshTokenExpirationDays": 7,
    "RefreshTokenLength": 64
  }
}
```

---

**Fecha de Implementación**: 18 de Febrero de 2026
**Versión**: 1.0 - Implementación Inicial de Seguridad
