# Implementación de Eliminación Lógica - Laboratorio 10

## ? Lo que se ha implementado

Se ha implementado completamente la **ELIMINACIÓN LÓGICA** en tu aplicación MVC con Entity Framework, incluyendo:

### 1. **Clases Parciales con Data Annotations**
   - ? `StudentMetadata.cs` - Validaciones y atributos de visualización para Student
   - ? `CourseMetadata.cs` - Validaciones y atributos de visualización para Course
   - ? `EnrollmentMetadata.cs` - Validaciones y atributos de visualización para Enrollment
   - ? Propiedad `IsDeleted` agregada a todas las clases parciales

### 2. **Controladores con Eliminación Lógica**
   - ? `StudentsController.cs` - CRUD completo con eliminación lógica
   - ? `CoursesController.cs` - CRUD completo con eliminación lógica
   - ? `EnrollmentsController.cs` - CRUD completo con eliminación lógica

### 3. **Vistas Completas**
   - ? Vistas para Students (Index, Create, Edit, Details, Delete)
   - ? Vistas para Courses (Index, Create, Edit, Details, Delete)
   - ? Vistas para Enrollments (Index, Create, Edit, Details, Delete)

### 4. **Script SQL**
   - ? `AgregarCampoIsDeleted.sql` - Script para agregar el campo a las tablas

---

## ?? Pasos para completar la implementación

### **Paso 1: Ejecutar el Script SQL**

1. Abre **SQL Server Management Studio (SSMS)**
2. Conéctate a tu servidor de base de datos
3. Abre el archivo `AgregarCampoIsDeleted.sql` (ubicado en la raíz de la solución)
4. Ejecuta el script (presiona F5 o click en "Execute")
5. Verifica que aparezcan los mensajes de éxito

### **Paso 2: Actualizar el Modelo EDMX**

1. En Visual Studio, abre el archivo `UniversityModel.edmx` (carpeta Models)
2. **Click derecho** en cualquier parte del diagrama
3. Selecciona **"Update Model from Database..."**
4. En la pestaña **"Refresh"**, marca las tres tablas:
   - ? Student
   - ? Course
   - ? Enrollment
5. Click en **"Finish"**
6. Verifica que el campo `IsDeleted` aparezca en el diagrama
7. **Guarda todo** (Ctrl+Shift+S)

### **Paso 3: Compilar el Proyecto**

1. Presiona **Ctrl+Shift+B** para compilar
2. Verifica que no haya errores (la compilación ya fue exitosa)

---

## ?? Características de la Eliminación Lógica

### **¿Qué es la Eliminación Lógica?**
En lugar de **eliminar físicamente** los registros de la base de datos (DELETE), la eliminación lógica solo **marca** el registro como eliminado usando el campo `IsDeleted = true`.

### **Ventajas:**
- ? Los datos no se pierden permanentemente
- ? Se puede recuperar información eliminada si es necesario
- ? Mantiene la integridad referencial
- ? Permite auditorías y seguimiento histórico

### **Cómo funciona en el código:**

#### **En los controladores:**
```csharp
// Método Index - Solo muestra registros activos
var students = db.Student.Where(s => !s.IsDeleted).ToList();

// Método Delete - Marca como eliminado en lugar de borrar
student.IsDeleted = true;
db.Entry(student).State = EntityState.Modified;
db.SaveChanges();
```

#### **En las vistas de Create:**
```csharp
student.IsDeleted = false; // Por defecto no eliminado
```

---

## ?? Pruebas a Realizar

### **1. Probar Students**
1. Ejecuta la aplicación (F5)
2. Navega a: `/Students`
3. **Crear:** Click en "Crear Nuevo", llena los datos (incluyendo email), guarda
4. **Editar:** Click en "Editar", modifica datos, guarda
5. **Ver Detalles:** Click en "Detalles"
6. **Eliminar:** Click en "Eliminar", confirma
7. ? Verifica que el estudiante ya no aparece en la lista

### **2. Probar Courses**
1. Navega a: `/Courses`
2. Realiza las mismas pruebas (crear, editar, ver, eliminar)
3. ? Verifica que funcionen las validaciones (título requerido, créditos entre 0-10)

### **3. Probar Enrollments**
1. Navega a: `/Enrollments`
2. **Crear:** Selecciona un estudiante y un curso, ingresa calificación
3. ? Verifica que solo aparezcan estudiantes y cursos NO eliminados
4. **Eliminar:** Elimina una inscripción
5. ? Verifica que ya no aparece en la lista

### **4. Verificar en la Base de Datos**
1. Abre SSMS
2. Ejecuta: 
```sql
SELECT * FROM Student WHERE IsDeleted = 1;
SELECT * FROM Course WHERE IsDeleted = 1;
SELECT * FROM Enrollment WHERE IsDeleted = 1;
```
3. ? Deberías ver los registros "eliminados" con `IsDeleted = 1`

---

## ?? Validaciones Implementadas

### **Student:**
- ? Apellido: Requerido, máximo 50 caracteres
- ? Nombre: Requerido, máximo 50 caracteres
- ? Email: Requerido, formato de email válido
- ? Fecha de inscripción: Formato de fecha

### **Course:**
- ? Título: Requerido, máximo 100 caracteres
- ? Créditos: Entre 0 y 10

### **Enrollment:**
- ? Curso: Requerido
- ? Estudiante: Requerido
- ? Calificación: Entre 0 y 20

---

## ?? Solución de Problemas

### **Error: El campo IsDeleted no existe**
- **Solución:** Ejecuta el script SQL y actualiza el modelo EDMX

### **Error: Las validaciones no funcionan**
- **Solución:** Verifica que existan los archivos `*Metadata.cs` en la carpeta Models

### **Error: No aparecen los controladores**
- **Solución:** Compila el proyecto (Ctrl+Shift+B) y reinicia Visual Studio

### **Error: Las vistas no se muestran correctamente**
- **Solución:** Verifica que exista la carpeta `Views/Students`, `Views/Courses` y `Views/Enrollments`

---

## ?? Rutas de Acceso

- **Students:** `http://localhost:{puerto}/Students`
- **Courses:** `http://localhost:{puerto}/Courses`
- **Enrollments:** `http://localhost:{puerto}/Enrollments`

---

## ?? Conceptos Aprendidos

1. ? **Eliminación Lógica vs Física**
2. ? **Data Annotations** para validaciones
3. ? **Clases Parciales** en Entity Framework
4. ? **CRUD completo** en MVC
5. ? **Filtrado de datos** con LINQ
6. ? **Actualización de modelos EDMX**

---

## ?? Notas Adicionales

- Los registros eliminados permanecen en la base de datos con `IsDeleted = 1`
- Los filtros en los controladores aseguran que solo se muestren registros activos
- Las validaciones se activan tanto del lado del cliente (JavaScript) como del servidor (C#)
- El campo `IsDeleted` se incluye en los métodos Edit para mantener su estado

---

**¡Implementación Completa! ??**

Todos los controladores, vistas y validaciones están listos. Solo falta ejecutar el script SQL y actualizar el modelo EDMX para comenzar a usar la eliminación lógica.
