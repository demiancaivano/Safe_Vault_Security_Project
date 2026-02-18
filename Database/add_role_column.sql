-- Agregar columna Role a la tabla Users
USE SafeVaultDB;

-- Agregar la columna Role con valor por defecto 'user'
ALTER TABLE Users 
ADD COLUMN Role VARCHAR(20) NOT NULL DEFAULT 'user';

-- Crear un usuario administrador de ejemplo (si no existe)
-- La contraseña es 'Admin123!' hasheada con BCrypt (workFactor 12)
-- Nota: Deberías cambiar esta contraseña después del primer login
INSERT INTO Users (Username, Email, PasswordHash, Role, CreatedAt)
SELECT 'admin', 'admin@safevault.com', '$2a$12$LQv3c1yqBWVHxkd0LHAkCOYz6TyxTjC2D5Pq6YW5ZLIq9T1nq8JMO', 'admin', NOW()
WHERE NOT EXISTS (
    SELECT 1 FROM Users WHERE Username = 'admin'
);

-- Verificar los cambios
SELECT UserID, Username, Email, Role, CreatedAt FROM Users;
