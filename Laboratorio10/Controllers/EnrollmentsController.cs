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
    public class EnrollmentsController : Controller
    {
        private UniversityBDEntities db = new UniversityBDEntities();

        // GET: Enrollments
        public ActionResult Index()
        {
     // Filtra solo los enrollments no eliminados e incluye cursos y estudiantes no eliminados
   var enrollments = db.Enrollment
   .Include(e => e.Course)
        .Include(e => e.Student)
        .Where(e => !e.IsDeleted && !e.Course.IsDeleted && !e.Student.IsDeleted)
    .ToList();
 return View(enrollments);
   }

   // GET: Enrollments/Recycle (Papelera)
        public ActionResult Recycle()
        {
   // Muestra solo las inscripciones eliminadas
    var deletedEnrollments = db.Enrollment
       .Include(e => e.Course)
         .Include(e => e.Student)
    .Where(e => e.IsDeleted)
           .ToList();
  return View(deletedEnrollments);
   }

        // POST: Enrollments/Restore/5
  [HttpPost]
        [ValidateAntiForgeryToken]
     public ActionResult Restore(int id)
     {
   Enrollment enrollment = db.Enrollment.Find(id);
   if (enrollment != null && enrollment.IsDeleted)
  {
   // Restaurar: marcar como no eliminado
      enrollment.IsDeleted = false;
   db.Entry(enrollment).State = EntityState.Modified;
 db.SaveChanges();
TempData["SuccessMessage"] = "Inscripción restaurada exitosamente.";
            }
   return RedirectToAction("Recycle");
   }

        // POST: Enrollments/PermanentDelete/5
  [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult PermanentDelete(int id)
    {
   Enrollment enrollment = db.Enrollment.Find(id);
     if (enrollment != null && enrollment.IsDeleted)
     {
       // Eliminación física permanente
       db.Enrollment.Remove(enrollment);
       db.SaveChanges();
     TempData["SuccessMessage"] = "Inscripción eliminada permanentemente.";
 }
        return RedirectToAction("Recycle");
   }

    // GET: Enrollments/Details/5
    public ActionResult Details(int? id)
        {
      if (id == null)
     {
     return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
   }
         Enrollment enrollment = db.Enrollment.Include(e => e.Course).Include(e => e.Student).FirstOrDefault(e => e.EnrollmentID == id);
  if (enrollment == null || enrollment.IsDeleted)
   {
          return HttpNotFound();
       }
     return View(enrollment);
        }

        // GET: Enrollments/Create
   public ActionResult Create()
    {
            // Solo mostrar cursos y estudiantes no eliminados
 ViewBag.CourseID = new SelectList(db.Course.Where(c => !c.IsDeleted), "CourseID", "Title");
       ViewBag.StudentID = new SelectList(db.Student.Where(s => !s.IsDeleted), "StudentID", "LastName");
    return View();
        }

    // POST: Enrollments/Create
   [HttpPost]
        [ValidateAntiForgeryToken]
     public ActionResult Create([Bind(Include = "EnrollmentID,Grade,CourseID,StudentID")] Enrollment enrollment)
        {
    if (ModelState.IsValid)
       {
    enrollment.IsDeleted = false; // Por defecto no eliminado
          db.Enrollment.Add(enrollment);
       db.SaveChanges();
   return RedirectToAction("Index");
  }

        ViewBag.CourseID = new SelectList(db.Course.Where(c => !c.IsDeleted), "CourseID", "Title", enrollment.CourseID);
            ViewBag.StudentID = new SelectList(db.Student.Where(s => !s.IsDeleted), "StudentID", "LastName", enrollment.StudentID);
 return View(enrollment);
        }

 // GET: Enrollments/Edit/5
  public ActionResult Edit(int? id)
        {
   if (id == null)
            {
   return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
      }
        Enrollment enrollment = db.Enrollment.Find(id);
   if (enrollment == null || enrollment.IsDeleted)
   {
     return HttpNotFound();
    }
            ViewBag.CourseID = new SelectList(db.Course.Where(c => !c.IsDeleted), "CourseID", "Title", enrollment.CourseID);
   ViewBag.StudentID = new SelectList(db.Student.Where(s => !s.IsDeleted), "StudentID", "LastName", enrollment.StudentID);
  return View(enrollment);
        }

   // POST: Enrollments/Edit/5
 [HttpPost]
        [ValidateAntiForgeryToken]
   public ActionResult Edit([Bind(Include = "EnrollmentID,Grade,CourseID,StudentID,IsDeleted")] Enrollment enrollment)
        {
         if (ModelState.IsValid)
{
      db.Entry(enrollment).State = EntityState.Modified;
   db.SaveChanges();
        return RedirectToAction("Index");
          }
            ViewBag.CourseID = new SelectList(db.Course.Where(c => !c.IsDeleted), "CourseID", "Title", enrollment.CourseID);
  ViewBag.StudentID = new SelectList(db.Student.Where(s => !s.IsDeleted), "StudentID", "LastName", enrollment.StudentID);
            return View(enrollment);
     }

   // GET: Enrollments/Delete/5
        public ActionResult Delete(int? id)
        {
     if (id == null)
     {
     return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
    }
  Enrollment enrollment = db.Enrollment.Include(e => e.Course).Include(e => e.Student).FirstOrDefault(e => e.EnrollmentID == id);
    if (enrollment == null || enrollment.IsDeleted)
    {
        return HttpNotFound();
     }
 return View(enrollment);
    }

        // POST: Enrollments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
   public ActionResult DeleteConfirmed(int id)
        {
            Enrollment enrollment = db.Enrollment.Find(id);
   if (enrollment != null)
            {
      // Eliminación lógica: solo marcamos como eliminado
          enrollment.IsDeleted = true;
    db.Entry(enrollment).State = EntityState.Modified;
    db.SaveChanges();
          TempData["SuccessMessage"] = "Inscripción movida a la papelera.";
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
