# ?? Guía de Pruebas - Sistema Universitario

## ?? IMPORTANTE: Cómo Usar la Aplicación Correctamente

### ? **ERROR COMÚN - HTTP 400 Bad Request**

**NO hagas esto:**
```
https://localhost:44303/Enrollments/Details
https://localhost:44303/Students/Details
https://localhost:44303/Courses/Details
```

**Esto causará un error 400** porque estos métodos requieren un ID.

### ? **Forma CORRECTA de usar la aplicación:**

---

## ?? PASO A PASO PARA PROBAR

### **1?? Iniciar la Aplicación**

1. Presiona **F5** en Visual Studio
2. Se abrirá el navegador en: `https://localhost:44303/`
3. Verás la **Página de Inicio** con 3 tarjetas grandes

---

### **2?? Probar STUDENTS (Estudiantes)**

#### **A. Ver la lista de estudiantes:**
- **Opción 1:** Click en el botón **"Ver Estudiantes"** en la página de inicio
- **Opción 2:** Click en **"????? Estudiantes"** en el menú superior
- **Opción 3:** Navega manualmente a: `https://localhost:44303/Students`

#### **B. Crear un estudiante:**
1. En la página Students, click en **"Crear Nuevo"**
2. Llena el formulario:
   - **Apellido:** (requerido) Ejemplo: García
   - **Nombre:** (requerido) Ejemplo: Juan
   - **Email:** (requerido, formato válido) Ejemplo: juan.garcia@university.com
   - **Fecha de Inscripción:** Ejemplo: 2024-01-15
3. Click en **"Crear"**
4. ? Serás redirigido a la lista y verás el estudiante creado

#### **C. Ver detalles de un estudiante:**
1. En la lista de estudiantes, click en el botón **"Detalles"** de cualquier estudiante
2. ? Verás toda la información del estudiante

#### **D. Editar un estudiante:**
1. En la lista, click en **"Editar"**
2. Modifica los datos
3. Click en **"Guardar"**
4. ? Los cambios se guardarán

#### **E. Eliminar un estudiante (Eliminación Lógica):**
1. En la lista, click en **"Eliminar"**
2. Confirma la eliminación
3. ? El estudiante desaparecerá de la lista pero quedará en la BD con `IsDeleted = 1`

---

### **3?? Probar COURSES (Cursos)**

#### **A. Ver la lista de cursos:**
- Click en **"Ver Cursos"** en la página de inicio
- O navega a: `https://localhost:44303/Courses`

#### **B. Crear un curso:**
1. Click en **"Crear Nuevo"**
2. Llena el formulario:
 - **Título:** (requerido) Ejemplo: Programación Web
   - **Créditos:** (0-10) Ejemplo: 4
3. Click en **"Crear"**
4. ? El curso aparecerá en la lista

#### **C. Probar validaciones:**
1. Intenta crear un curso sin título ? ? Error: "El título es requerido"
2. Intenta poner créditos > 10 ? ? Error: "Los créditos deben estar entre 0 y 10"

#### **D. Editar y Eliminar:**
- Mismos pasos que con Students

---

### **4?? Probar ENROLLMENTS (Inscripciones)**

#### **REQUISITO PREVIO:**
?? **Debes tener al menos:**
- 1 Estudiante creado
- 1 Curso creado

#### **A. Ver la lista de inscripciones:**
- Click en **"Ver Inscripciones"** en la página de inicio
- O navega a: `https://localhost:44303/Enrollments`

#### **B. Crear una inscripción:**
1. Click en **"Crear Nueva"**
2. Llena el formulario:
   - **Curso:** Selecciona un curso del dropdown
 - **Estudiante:** Selecciona un estudiante del dropdown
   - **Calificación:** (0-20) Ejemplo: 16.5
3. Click en **"Crear"**
4. ? La inscripción aparecerá mostrando el nombre del curso y del estudiante

#### **C. Verificar filtros:**
1. Elimina un estudiante
2. Ve a crear una inscripción
3. ? El estudiante eliminado NO aparecerá en el dropdown
4. Lo mismo ocurre con cursos eliminados

---

## ?? RUTAS VÁLIDAS DE LA APLICACIÓN

### ? **Rutas que FUNCIONAN:**

#### **Página Principal:**
```
https://localhost:44303/
https://localhost:44303/Home
https://localhost:44303/Home/Index
```

#### **Students:**
```
https://localhost:44303/Students
https://localhost:44303/Students/Index
https://localhost:44303/Students/Create
https://localhost:44303/Students/Details/1    ? Requiere ID válido
https://localhost:44303/Students/Edit/1       ? Requiere ID válido
https://localhost:44303/Students/Delete/1     ? Requiere ID válido
```

#### **Courses:**
```
https://localhost:44303/Courses
https://localhost:44303/Courses/Index
https://localhost:44303/Courses/Create
https://localhost:44303/Courses/Details/1  ? Requiere ID válido
https://localhost:44303/Courses/Edit/1        ? Requiere ID válido
https://localhost:44303/Courses/Delete/1      ? Requiere ID válido
```

#### **Enrollments:**
```
https://localhost:44303/Enrollments
https://localhost:44303/Enrollments/Index
https://localhost:44303/Enrollments/Create
https://localhost:44303/Enrollments/Details/1  ? Requiere ID válido
https://localhost:44303/Enrollments/Edit/1     ? Requiere ID válido
https://localhost:44303/Enrollments/Delete/1   ? Requiere ID válido
```

### ? **Rutas que DAN ERROR 400:**

```
https://localhost:44303/Students/Details     ? SIN ID = ERROR
https://localhost:44303/Students/Edit ? SIN ID = ERROR
https://localhost:44303/Students/Delete      ? SIN ID = ERROR
https://localhost:44303/Courses/Details      ? SIN ID = ERROR
https://localhost:44303/Enrollments/Details  ? SIN ID = ERROR
```

---

## ?? VERIFICAR ELIMINACIÓN LÓGICA

### **En la Aplicación:**
1. Crea un estudiante (ejemplo: Juan García)
2. Elimínalo desde la lista
3. ? Ya no aparece en la lista de Students
4. ? Ya no aparece en el dropdown de Enrollments

### **En la Base de Datos:**
1. Abre **SQL Server Management Studio**
2. Ejecuta:
```sql
USE UniversityDB;

-- Ver todos los estudiantes (incluyendo eliminados)
SELECT * FROM Student;

-- Ver solo eliminados
SELECT * FROM Student WHERE IsDeleted = 1;

-- Ver solo activos
SELECT * FROM Student WHERE IsDeleted = 0;
```

3. ? Deberías ver que el estudiante eliminado tiene `IsDeleted = 1`

---

## ?? CHECKLIST DE PRUEBAS

### **Students:**
- [ ] Puedo acceder a la lista de estudiantes
- [ ] Puedo crear un estudiante nuevo
- [ ] Las validaciones funcionan (campos requeridos, email válido)
- [ ] Puedo ver los detalles de un estudiante
- [ ] Puedo editar un estudiante
- [ ] Puedo eliminar un estudiante
- [ ] El estudiante eliminado no aparece en la lista
- [ ] El estudiante eliminado sigue en la BD con IsDeleted = 1

### **Courses:**
- [ ] Puedo acceder a la lista de cursos
- [ ] Puedo crear un curso nuevo
- [ ] Las validaciones funcionan (título requerido, créditos 0-10)
- [ ] Puedo ver los detalles de un curso
- [ ] Puedo editar un curso
- [ ] Puedo eliminar un curso
- [ ] El curso eliminado no aparece en la lista

### **Enrollments:**
- [ ] Puedo acceder a la lista de inscripciones
- [ ] Puedo crear una inscripción
- [ ] Solo aparecen estudiantes activos en el dropdown
- [ ] Solo aparecen cursos activos en el dropdown
- [ ] Puedo ver los detalles de una inscripción
- [ ] Puedo editar una inscripción
- [ ] Puedo eliminar una inscripción

### **Navegación:**
- [ ] La página de inicio tiene 3 tarjetas con enlaces
- [ ] El menú superior tiene enlaces a todas las secciones
- [ ] Todos los botones funcionan correctamente
- [ ] Los enlaces "Volver a la Lista" funcionan

---

## ?? SOLUCIÓN DE PROBLEMAS COMUNES

### **Error 400 - Bad Request**
**Causa:** Intentaste acceder a Details/Edit/Delete sin un ID
**Solución:** Siempre accede desde la lista haciendo click en los botones

### **Error 404 - Not Found**
**Causa:** El ID no existe o el registro está eliminado
**Solución:** Verifica que el registro exista y no esté eliminado

### **Los dropdowns están vacíos**
**Causa:** No hay datos en la base de datos o todos están eliminados
**Solución:** Crea al menos 1 estudiante y 1 curso

### **Las validaciones no aparecen**
**Causa:** Falta incluir los scripts de validación
**Solución:** Verifica que las vistas tengan `@section Scripts { @Scripts.Render("~/bundles/jqueryval") }`

---

## ? FLUJO DE PRUEBA COMPLETO

### **Orden recomendado:**

1. **Crear 3 estudiantes:**
   - Juan García (juan.garcia@university.com)
   - María López (maria.lopez@university.com)
   - Pedro Martínez (pedro.martinez@university.com)

2. **Crear 3 cursos:**
   - Programación Web (4 créditos)
   - Base de Datos (5 créditos)
   - Redes (3 créditos)

3. **Crear 3 inscripciones:**
   - Juan García ? Programación Web ? Calificación: 18
   - María López ? Base de Datos ? Calificación: 16
   - Pedro Martínez ? Redes ? Calificación: 15

4. **Probar eliminación lógica:**
   - Elimina a Juan García
   - Verifica que no aparece en Students
   - Verifica que no aparece en el dropdown de Enrollments
   - Verifica en la BD que tiene IsDeleted = 1

5. **Verificar integridad:**
   - La inscripción de Juan sigue apareciendo (si no fue eliminada)
   - Los cursos funcionan normalmente

---

## ?? RESUMEN

? **Siempre navega desde:**
- Página de inicio
- Menú superior
- Botones en las listas

? **NO escribas URLs manualmente** con /Details /Edit /Delete sin ID

? **La eliminación lógica funciona:** Los datos no se pierden, solo se marcan como IsDeleted = 1

---

**¡Todo está funcionando correctamente!** ??

El error que viste fue porque intentaste acceder directamente a una URL sin ID.
Usa los botones y enlaces de la aplicación para navegar.
