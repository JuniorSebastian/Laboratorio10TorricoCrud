-- Script SQL para agregar el campo IsDeleted a las tablas
-- Ejecutar este script en SQL Server Management Studio

USE UniversityDB;
GO

-- Agregar campo IsDeleted a la tabla Student
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Student]') AND name = 'IsDeleted')
BEGIN
    ALTER TABLE Student ADD IsDeleted BIT NOT NULL DEFAULT 0;
    PRINT 'Campo IsDeleted agregado a la tabla Student';
END
ELSE
BEGIN
    PRINT 'El campo IsDeleted ya existe en la tabla Student';
END
GO

-- Agregar campo IsDeleted a la tabla Course
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Course]') AND name = 'IsDeleted')
BEGIN
    ALTER TABLE Course ADD IsDeleted BIT NOT NULL DEFAULT 0;
    PRINT 'Campo IsDeleted agregado a la tabla Course';
END
ELSE
BEGIN
    PRINT 'El campo IsDeleted ya existe en la tabla Course';
END
GO

-- Agregar campo IsDeleted a la tabla Enrollment
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Enrollment]') AND name = 'IsDeleted')
BEGIN
    ALTER TABLE Enrollment ADD IsDeleted BIT NOT NULL DEFAULT 0;
    PRINT 'Campo IsDeleted agregado a la tabla Enrollment';
END
ELSE
BEGIN
    PRINT 'El campo IsDeleted ya existe en la tabla Enrollment';
END
GO

PRINT 'Script ejecutado correctamente';
GO
