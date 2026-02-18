-- Script para agregar la tabla RefreshTokens a SafeVaultDB
-- Ejecutar este script si la tabla RefreshTokens no existe

USE SafeVaultDB;

CREATE TABLE IF NOT EXISTS `RefreshTokens` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `UserId` int NOT NULL,
    `Token` varchar(500) CHARACTER SET utf8mb4 NOT NULL,
    `ExpiryDate` datetime(6) NOT NULL,
    `IsRevoked` tinyint(1) NOT NULL DEFAULT 0,
    `CreatedAt` datetime(6) NOT NULL,
    CONSTRAINT `PK_RefreshTokens` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_RefreshTokens_Users_UserId` FOREIGN KEY (`UserId`) REFERENCES `Users` (`UserID`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;

CREATE INDEX `IX_RefreshTokens_UserId` ON `RefreshTokens` (`UserId`);

-- Verificar que la tabla fue creada
SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA='SafeVaultDB' AND TABLE_NAME='RefreshTokens';
