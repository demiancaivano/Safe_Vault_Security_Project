-- Crear la base de datos SafeVault
CREATE DATABASE IF NOT EXISTS SafeVaultDB;

-- Usar la base de datos
USE SafeVaultDB;

-- Crear la tabla Users
CREATE TABLE Users (
    UserID INT PRIMARY KEY AUTO_INCREMENT,
    Username VARCHAR(100) NOT NULL,
    Email VARCHAR(100) NOT NULL,
    PasswordHash VARCHAR(255) NOT NULL,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Verificar que la tabla se creó correctamente
DESCRIBE Users;
