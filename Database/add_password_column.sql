USE SafeVaultDB;

-- Ver la estructura actual de la tabla
DESCRIBE Users;

-- Agregar la columna PasswordHash
ALTER TABLE Users ADD COLUMN PasswordHash VARCHAR(255) NOT NULL DEFAULT '';

-- Verificar la nueva estructura
DESCRIBE Users;
