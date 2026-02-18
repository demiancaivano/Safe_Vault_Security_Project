USE SafeVaultDB;

-- Verificar si ya existe el usuario admin
SET @admin_exists = (SELECT COUNT(*) FROM Users WHERE Username = 'admin');

-- Insertar admin solo si no existe
INSERT INTO Users (Username, Email, PasswordHash, Role, CreatedAt)
SELECT 'admin', 'admin@safevault.com', '$2a$12$LQv3c1yqBWVHxkd0LHAkCOYz6TyxTjC2D5Pq6YW5ZLIq9T1nq8JMO', 'admin', NOW()
FROM DUAL
WHERE @admin_exists = 0;

-- Mostrar resultado
SELECT UserID, Username, Email, Role, CreatedAt FROM Users;
