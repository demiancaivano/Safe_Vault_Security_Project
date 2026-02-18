# Guía de Ejecución de Tests - SafeVault

## ✅ Estado Actual de los Tests

### Tests Unitarios (AuthServiceTests)
**Estado**: ✅ **16 de 16 PASANDO**

```powershell
# Ejecutar solo tests unitarios
cd SafeVault.Tests
dotnet test --filter "FullyQualifiedName~AuthServiceTests"
```

**Cobertura**:
- ✅ Registro con rol válido (user/admin)
- ✅ Registro con rol inválido (default a user)
- ✅ Registro con datos duplicados (username/email)
- ✅ Login con credenciales válidas/inválidas
- ✅ Verificación de existencia de usuarios
- ✅ Verificación de existencia de emails  
- ✅ Hashing correcto de contraseñas (BCrypt)
- ✅ Diferentes hashes para misma contraseña (salt verification)

### Tests de Integración
**Estado**: ⏳ **Requieren configuración adicional**

Los tests de integración (LoginPageTests, RegisterPageTests, RBACTests) requieren:
1. WebApplicationFactory configurado correctamente
2. IAuthService registrado en el contenedor DI del test
3. Base de datos en memoria configurada

## 📋 Comandos Útiles

### Ejecutar Todos los Tests
```powershell
cd SafeVault.Tests
dotnet test
```

### Ejecutar Tests por Categoría
```powershell
# Solo tests unitarios de AuthService
dotnet test --filter "FullyQualifiedName~AuthServiceTests"

# Solo tests de Login
dotnet test --filter "FullyQualifiedName~LoginPageTests"

# Solo tests de Register
dotnet test --filter "FullyQualifiedName~RegisterPageTests"

# Solo tests de RBAC
dotnet test --filter "FullyQualifiedName~RBACTests"
```

### Ejecutar un Test Específico
```powershell
# Ejemplo: test de registro con rol válido
dotnet test --filter "FullyQualifiedName~RegisterAsync_WithValidData_ShouldCreateUser"
```

### Ver Salida Detallada
```powershell
dotnet test --verbosity detailed
```

### Ver Solo Resumen
```powershell
dotnet test --verbosity minimal
```

## 📊 Resultados de Última Ejecución

### Tests Unitarios (AuthServiceTests)
```
Total: 16 tests
✅ Correctos: 16
❌ Con errores: 0
⏭️ Omitidos: 0
⏱️ Duración: 9.9s
```

## 🔧 Resolución de Problemas

### Problema: "No service for type 'SafeVault.Services.AuthService'"
**Solución**: Los tests de integración necesitan configuración adicional de DI.

### Problema: Compilación falla
**Solución**: 
```powershell
# Limpiar y rebuild
cd SafeVault.Tests
dotnet clean
dotnet build
```

### Problema: Base de datos conflictos
**Nota**: Los tests unitarios usan base de datos en memoria (no afectan MySQL).

## 📁 Estructura de Tests

```
SafeVault.Tests/
├── Services/
│   └── AuthServiceTests.cs          (✅ 16 tests - PASANDO)
├── Pages/
│   ├── LoginPageTests.cs            (⏳ 8 tests - Configuración pendiente)
│   └── RegisterPageTests.cs         (⏳ 11 tests - Configuración pendiente)
└── Authorization/
    └── RBACTests.cs                 (⏳ 19 tests - Configuración pendiente)
```

## 🎯 Tests Disponibles

### AuthServiceTests (16 tests) ✅
1. RegisterAsync_WithValidData_ShouldCreateUser
2. RegisterAsync_WithDefaultRole_ShouldCreateUserWithUserRole
3. RegisterAsync_WithAdminRole_ShouldCreateAdminUser
4. RegisterAsync_WithInvalidRole_ShouldDefaultToUserRole
5. RegisterAsync_WithDuplicateUsername_ShouldReturnNull
6. RegisterAsync_WithDuplicateEmail_ShouldReturnNull
7. LoginAsync_WithValidCredentials_ShouldReturnUser
8. LoginAsync_WithInvalidUsername_ShouldReturnNull
9. LoginAsync_WithInvalidPassword_ShouldReturnNull
10. LoginAsync_ShouldReturnUserWithCorrectRole
11. UserExistsAsync_WithExistingUsername_ShouldReturnTrue
12. UserExistsAsync_WithNonExistingUsername_ShouldReturnFalse
13. EmailExistsAsync_WithExistingEmail_ShouldReturnTrue
14. EmailExistsAsync_WithNonExistingEmail_ShouldReturnFalse
15. RegisterAsync_ShouldHashPassword
16. RegisterAsync_ShouldCreateDifferentHashesForSamePassword

## 💡 Próximos Pasos

Para habilitar los tests de integración:
1. Configurar WebApplicationFactory en los tests
2. Registrar IAuthService en Program.cs
3. Configurar servicios de test en Setup()

## 📖 Más Información

Para detalles completos de todos los tests planeados, consulta:
- [TEST_DOCUMENTATION.md](../TEST_DOCUMENTATION.md)
