-- Script SQL para insertar datos de prueba
-- Ejecutar este script en SQL Server Management Studio DESPUÉS de ejecutar AgregarCampoIsDeleted.sql

USE UniversityDB;
GO

-- Limpiar datos existentes (opcional)
-- DELETE FROM Enrollment;
-- DELETE FROM Student;
-- DELETE FROM Course;

-- Insertar Estudiantes de prueba
IF NOT EXISTS (SELECT 1 FROM Student WHERE Email = 'juan.garcia@university.com')
BEGIN
    INSERT INTO Student (LastName, FirstName, Email, EnrollmentDate, IsDeleted)
  VALUES 
    ('García', 'Juan', 'juan.garcia@university.com', '2024-01-15', 0),
  ('López', 'María', 'maria.lopez@university.com', '2024-01-20', 0),
('Martínez', 'Pedro', 'pedro.martinez@university.com', '2024-02-01', 0),
        ('Rodríguez', 'Ana', 'ana.rodriguez@university.com', '2024-02-05', 0),
      ('Fernández', 'Carlos', 'carlos.fernandez@university.com', '2024-02-10', 0);
  
    PRINT 'Estudiantes insertados correctamente';
END
ELSE
BEGIN
    PRINT 'Los estudiantes ya existen';
END
GO

-- Insertar Cursos de prueba
IF NOT EXISTS (SELECT 1 FROM Course WHERE Title = 'Programación Web')
BEGIN
    INSERT INTO Course (Title, Credits, IsDeleted)
    VALUES 
        ('Programación Web', 4, 0),
  ('Base de Datos', 5, 0),
        ('Redes y Comunicaciones', 3, 0),
        ('Ingeniería de Software', 4, 0),
    ('Inteligencia Artificial', 5, 0);
    
    PRINT 'Cursos insertados correctamente';
END
ELSE
BEGIN
    PRINT 'Los cursos ya existen';
END
GO

-- Insertar Inscripciones de prueba (solo si existen estudiantes y cursos)
DECLARE @StudentID1 INT, @StudentID2 INT, @StudentID3 INT;
DECLARE @CourseID1 INT, @CourseID2 INT, @CourseID3 INT;

-- Obtener IDs de estudiantes
SELECT @StudentID1 = StudentID FROM Student WHERE Email = 'juan.garcia@university.com';
SELECT @StudentID2 = StudentID FROM Student WHERE Email = 'maria.lopez@university.com';
SELECT @StudentID3 = StudentID FROM Student WHERE Email = 'pedro.martinez@university.com';

-- Obtener IDs de cursos
SELECT @CourseID1 = CourseID FROM Course WHERE Title = 'Programación Web';
SELECT @CourseID2 = CourseID FROM Course WHERE Title = 'Base de Datos';
SELECT @CourseID3 = CourseID FROM Course WHERE Title = 'Redes y Comunicaciones';

-- Insertar inscripciones si no existen
IF @StudentID1 IS NOT NULL AND @CourseID1 IS NOT NULL
BEGIN
    IF NOT EXISTS (SELECT 1 FROM Enrollment WHERE StudentID = @StudentID1 AND CourseID = @CourseID1)
    BEGIN
        INSERT INTO Enrollment (Grade, CourseID, StudentID, IsDeleted)
  VALUES 
            (18.0, @CourseID1, @StudentID1, 0),
   (16.5, @CourseID2, @StudentID2, 0),
        (15.0, @CourseID3, @StudentID3, 0),
   (17.5, @CourseID1, @StudentID2, 0),
 (19.0, @CourseID2, @StudentID1, 0);
        
        PRINT 'Inscripciones insertadas correctamente';
    END
    ELSE
    BEGIN
        PRINT 'Las inscripciones ya existen';
    END
END
ELSE
BEGIN
 PRINT 'ERROR: No se encontraron estudiantes o cursos. Ejecuta primero las inserciones anteriores.';
END
GO

-- Verificar datos insertados
PRINT '========================================';
PRINT 'RESUMEN DE DATOS INSERTADOS:';
PRINT '========================================';

PRINT 'Estudiantes activos:';
SELECT StudentID, LastName, FirstName, Email FROM Student WHERE IsDeleted = 0;

PRINT 'Cursos activos:';
SELECT CourseID, Title, Credits FROM Course WHERE IsDeleted = 0;

PRINT 'Inscripciones activas:';
SELECT 
    e.EnrollmentID,
    s.LastName + ', ' + s.FirstName AS Estudiante,
 c.Title AS Curso,
  e.Grade AS Calificacion
FROM Enrollment e
INNER JOIN Student s ON e.StudentID = s.StudentID
INNER JOIN Course c ON e.CourseID = c.CourseID
WHERE e.IsDeleted = 0 AND s.IsDeleted = 0 AND c.IsDeleted = 0;

PRINT '========================================';
PRINT 'Script completado exitosamente';
PRINT '========================================';
GO
