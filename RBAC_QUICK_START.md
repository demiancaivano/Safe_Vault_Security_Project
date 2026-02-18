# Guía Rápida: RBAC en SafeVault

## 🚀 Inicio Rápido

### Paso 1: Aplicar Migración de Base de Datos

Ejecuta uno de estos comandos para agregar la columna `Role` a la tabla Users:

**Opción A - Script PowerShell (Recomendado):**
```powershell
.\apply_rbac_migration.ps1
```

**Opción B - Comando directo (reemplaza TU_PASSWORD):**
```powershell
Get-Content Database\add_role_column.sql | mysql -u root -pTU_PASSWORD SafeVaultDB
```

**Opción C - MySQL Cliente:**
```bash
mysql -u root -p SafeVaultDB < Database\add_role_column.sql
```

### Paso 2: Ejecutar la Aplicación

```powershell
dotnet run
```

### Paso 3: Probar el Sistema

#### Como Administrador:
1. Navega a `https://localhost:5001/Login`
2. Credenciales:
   - **Username:** `admin`
   - **Password:** `Admin123!`
3. Serás redirigido a `/Admin/Dashboard`
4. Puedes acceder a:
   - Panel de Administración
   - Gestionar Usuarios
   - Configuración

#### Como Usuario Regular:
1. Navega a `https://localhost:5001/Register`
2. Crea una cuenta nueva (se asignará rol `user` automáticamente)
3. Inicia sesión
4. Intentar acceder a `/Admin/Dashboard` → Redirige a `/AccessDenied` ❌

---

## 📋 Resumen de Roles

| Rol | Acceso | Restricciones |
|-----|--------|---------------|
| **admin** | Todas las páginas + Panel de Administración | Ninguna |
| **user** | Páginas públicas + páginas autenticadas | No puede acceder a `/Admin/*` |
| **Anónimo** | Solo páginas públicas | No puede acceder a páginas protegidas |

---

## 🛡️ Páginas por Nivel de Acceso

### ✅ Públicas (Sin autenticación)
- `/` - Home
- `/Privacy` - Privacidad
- `/Login` - Iniciar Sesión
- `/Register` - Registrarse

### 🔒 Protegidas (Requiere autenticación)
- `/WebForm` - Formulario Web

### 👑 Administración (Solo admin)
- `/Admin/Dashboard` - Panel de Control
- `/Admin/Users` - Gestionar Usuarios
- `/Admin/Settings` - Configuración

---

## 🔧 Cambiar Rol de Usuario

### Desde el Panel de Administración:
1. Login como admin
2. Ir a `/Admin/Users`
3. Click en "Cambiar Rol" para el usuario deseado
4. El rol cambiará de `user` a `admin` o viceversa

### Manualmente en Base de Datos:
```sql
-- Promover usuario a admin
UPDATE Users SET Role = 'admin' WHERE Username = 'nombreusuario';

-- Degradar admin a user
UPDATE Users SET Role = 'user' WHERE Username = 'nombreusuario';
```

---

## ⚠️ IMPORTANTE

1. **Cambia la contraseña del admin** después del primer login:
   - Actualmente: `Admin123!`
   - No hay interfaz para cambiar contraseña aún (hazlo en BD)

2. **No elimines el último admin** o perderás acceso al panel

3. **Las contraseñas están hasheadas** con BCrypt (workFactor 12)

---

## 📚 Documentación Completa

Para más detalles, consulta [RBAC_IMPLEMENTATION.md](RBAC_IMPLEMENTATION.md)

---

## 🎯 Testing Rápido

```powershell
# 1. Aplicar migración
.\apply_rbac_migration.ps1

# 2. Ejecutar aplicación
dotnet run

# 3. En navegador:
# - Ir a https://localhost:5001
# - Login con admin / Admin123!
# - Ver panel de administración
# - Crear nuevo usuario regular
# - Logout y login con nuevo usuario
# - Intentar acceder a /Admin/Dashboard (debe fallar)
```

---

✨ **¡RBAC implementado exitosamente!**
