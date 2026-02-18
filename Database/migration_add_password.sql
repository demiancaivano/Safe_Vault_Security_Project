-- Script de migración para agregar el campo PasswordHash a la tabla Users existente

USE SafeVaultDB;

-- Verificar si la columna ya existe
SELECT COLUMN_NAME 
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'Users' AND COLUMN_NAME = 'PasswordHash';

-- Agregar la columna PasswordHash si no existe
ALTER TABLE Users
ADD COLUMN PasswordHash VARCHAR(255) NOT NULL DEFAULT '';

-- Verificar que la columna se agregó correctamente
DESCRIBE Users;
