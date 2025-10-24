using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Laboratorio10.Models;

namespace Laboratorio10.Controllers
{
    public class StudentsController : Controller
    {
        private UniversityBDEntities db = new UniversityBDEntities();

        // GET: Students
        public ActionResult Index()
        {
     // Filtra solo los estudiantes no eliminados
            var students = db.Student.Where(s => !s.IsDeleted).ToList();
 return View(students);
   }

  // GET: Students/Recycle (Papelera)
        public ActionResult Recycle()
        {
   // Muestra solo los estudiantes eliminados
            var deletedStudents = db.Student.Where(s => s.IsDeleted).ToList();
return View(deletedStudents);
        }

      // POST: Students/Restore/5
        [HttpPost]
     [ValidateAntiForgeryToken]
        public ActionResult Restore(int id)
        {
     Student student = db.Student.Find(id);
            if (student != null && student.IsDeleted)
            {
      // Restaurar: marcar como no eliminado
             student.IsDeleted = false;
    db.Entry(student).State = EntityState.Modified;
        db.SaveChanges();
        TempData["SuccessMessage"] = "Estudiante restaurado exitosamente.";
        }
     return RedirectToAction("Recycle");
        }

      // POST: Students/PermanentDelete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult PermanentDelete(int id)
        {
          Student student = db.Student.Find(id);
          if (student != null && student.IsDeleted)
            {
         // Eliminación física permanente
           db.Student.Remove(student);
                db.SaveChanges();
       TempData["SuccessMessage"] = "Estudiante eliminado permanentemente.";
     }
    return RedirectToAction("Recycle");
}

        // GET: Students/Details/5
        public ActionResult Details(int? id)
        {
     if (id == null)
   {
     return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
    }
     Student student = db.Student.Find(id);
  if (student == null || student.IsDeleted)
    {
    return HttpNotFound();
        }
return View(student);
     }

        // GET: Students/Create
     public ActionResult Create()
   {
            return View();
        }

        // POST: Students/Create
     [HttpPost]
        [ValidateAntiForgeryToken]
      public ActionResult Create([Bind(Include = "StudentID,LastName,FirstName,Email,EnrollmentDate")] Student student)
        {
            if (ModelState.IsValid)
     {
                student.IsDeleted = false; // Por defecto no eliminado
             db.Student.Add(student);
            db.SaveChanges();
   return RedirectToAction("Index");
      }

     return View(student);
        }

        // GET: Students/Edit/5
        public ActionResult Edit(int? id)
        {
    if (id == null)
     {
        return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
       }
            Student student = db.Student.Find(id);
     if (student == null || student.IsDeleted)
         {
        return HttpNotFound();
            }
       return View(student);
     }

  // POST: Students/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
      public ActionResult Edit([Bind(Include = "StudentID,LastName,FirstName,Email,EnrollmentDate,IsDeleted")] Student student)
        {
    if (ModelState.IsValid)
            {
    db.Entry(student).State = EntityState.Modified;
      db.SaveChanges();
          return RedirectToAction("Index");
 }
  return View(student);
        }

        // GET: Students/Delete/5
        public ActionResult Delete(int? id)
        {
    if (id == null)
      {
       return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
       }
  Student student = db.Student.Find(id);
       if (student == null || student.IsDeleted)
        {
          return HttpNotFound();
     }
          return View(student);
        }

        // POST: Students/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
   public ActionResult DeleteConfirmed(int id)
        {
            Student student = db.Student.Find(id);
 if (student != null)
  {
       // Eliminación lógica: solo marcamos como eliminado
          student.IsDeleted = true;
    db.Entry(student).State = EntityState.Modified;
    db.SaveChanges();
     TempData["SuccessMessage"] = "Estudiante movido a la papelera.";
   }
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
          if (disposing)
          {
       db.Dispose();
   }
            base.Dispose(disposing);
        }
    }
}
