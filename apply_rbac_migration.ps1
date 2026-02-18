# Script para aplicar migracion RBAC
Write-Host "Aplicando migracion RBAC a SafeVault..." -ForegroundColor Cyan

# Leer contrasena de forma segura
$password = Read-Host "Ingresa la contrasena de MySQL root" -AsSecureString
$BSTR = [System.Runtime.InteropServices.Marshal]::SecureStringToBSTR($password)
$plainPassword = [System.Runtime.InteropServices.Marshal]::PtrToStringAuto($BSTR)

# Ejecutar script SQL
try {
    Get-Content Database\add_role_column.sql | mysql -u root -p$plainPassword SafeVaultDB 2>&1
    
    if ($LASTEXITCODE -eq 0) {
        Write-Host "OK - Migracion aplicada exitosamente" -ForegroundColor Green
        
        # Verificar columna Role
        Write-Host ""
        Write-Host "Verificando estructura de tabla Users..." -ForegroundColor Cyan
        mysql -u root -p$plainPassword SafeVaultDB -e "DESCRIBE Users;" 2>&1
        
        # Mostrar usuarios
        Write-Host ""
        Write-Host "Usuarios creados:" -ForegroundColor Cyan
        mysql -u root -p$plainPassword SafeVaultDB -e "SELECT UserID, Username, Email, Role, CreatedAt FROM Users;" 2>&1
    } else {
        Write-Host "ERROR - Error al aplicar migracion" -ForegroundColor Red
    }
} catch {
    Write-Host "ERROR: $_" -ForegroundColor Red
}
