-- =============================================
-- Script de Base de Datos: GestionBeneficiarios
-- =============================================

-- Crear base de datos
CREATE DATABASE GestionBeneficiarios;
GO

USE GestionBeneficiarios;
GO

-- Tabla DocumentoIdentidad
CREATE TABLE DocumentoIdentidad (
    Id INT IDENTITY PRIMARY KEY,
    Nombre VARCHAR(50) NOT NULL,
    Abreviatura VARCHAR(10) NOT NULL,
    Pais VARCHAR(50) NULL,
    Longitud INT NOT NULL,
    SoloNumeros BIT NOT NULL,
    Activo BIT NOT NULL DEFAULT 1
);
GO

-- Insertar datos de ejemplo
INSERT INTO DocumentoIdentidad (Nombre, Abreviatura, Pais, Longitud, SoloNumeros, Activo)
VALUES
('Documento Nacional de Identidad', 'DNI', 'Perú', 8, 1, 1),
('Pasaporte', 'PAS', 'España', 9, 0, 1),
('Carné de Extranjería', 'CE', 'Perú', 9, 1, 1),
('Documento Inactivo', 'OLD', 'Chile', 6, 1, 0);
GO

-- Tabla Beneficiario
CREATE TABLE Beneficiario (
    Id INT IDENTITY PRIMARY KEY,
    Nombres VARCHAR(100) NOT NULL,
    Apellidos VARCHAR(100) NOT NULL,
    DocumentoIdentidadId INT NOT NULL FOREIGN KEY REFERENCES DocumentoIdentidad(Id),
    NumeroDocumento VARCHAR(20) NOT NULL,
    FechaNacimiento DATE NOT NULL,
    Sexo CHAR(1) NOT NULL
);
GO

-- SP Listar Beneficiarios
CREATE PROCEDURE sp_ListarBeneficiarios
AS
BEGIN
    SELECT 
        b.Id,
        b.Nombres,
        b.Apellidos,
        b.DocumentoIdentidadId,
        b.NumeroDocumento,
        CONVERT(date, b.FechaNacimiento) AS FechaNacimiento,
        b.Sexo,
        d.Abreviatura AS TipoDocumento
    FROM Beneficiario b
    INNER JOIN DocumentoIdentidad d 
        ON b.DocumentoIdentidadId = d.Id;
END;
GO

-- SP Insertar Beneficiario
CREATE PROCEDURE sp_InsertarBeneficiario
    @Nombres VARCHAR(100),
    @Apellidos VARCHAR(100),
    @DocumentoIdentidadId INT,
    @NumeroDocumento VARCHAR(20),
    @FechaNacimiento DATE,
    @Sexo CHAR(1)
AS
BEGIN
    INSERT INTO Beneficiario (Nombres, Apellidos, DocumentoIdentidadId, NumeroDocumento, FechaNacimiento, Sexo)
    VALUES (@Nombres, @Apellidos, @DocumentoIdentidadId, @NumeroDocumento, @FechaNacimiento, @Sexo)
END
GO

-- SP Actualizar Beneficiario
CREATE PROCEDURE sp_ActualizarBeneficiario
    @Id INT,
    @Nombres VARCHAR(100),
    @Apellidos VARCHAR(100),
    @DocumentoIdentidadId INT,
    @NumeroDocumento VARCHAR(20),
    @FechaNacimiento DATE,
    @Sexo CHAR(1)
AS
BEGIN
    UPDATE Beneficiario
    SET Nombres=@Nombres,
        Apellidos=@Apellidos,
        DocumentoIdentidadId=@DocumentoIdentidadId,
        NumeroDocumento=@NumeroDocumento,
        FechaNacimiento=@FechaNacimiento,
        Sexo=@Sexo
    WHERE Id=@Id
END
GO

-- SP Eliminar Beneficiario
CREATE PROCEDURE sp_EliminarBeneficiario
    @Id INT
AS
BEGIN
    DELETE FROM Beneficiario WHERE Id=@Id
END
GO
