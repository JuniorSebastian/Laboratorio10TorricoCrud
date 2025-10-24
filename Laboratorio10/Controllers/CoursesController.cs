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
    public class CoursesController : Controller
    {
        private UniversityBDEntities db = new UniversityBDEntities();

   // GET: Courses
    public ActionResult Index()
        {
       // Filtra solo los cursos no eliminados
       var courses = db.Course.Where(c => !c.IsDeleted).ToList();
    return View(courses);
        }

        // GET: Courses/Recycle (Papelera)
  public ActionResult Recycle()
        {
         // Muestra solo los cursos eliminados
 var deletedCourses = db.Course.Where(c => c.IsDeleted).ToList();
            return View(deletedCourses);
   }

        // POST: Courses/Restore/5
     [HttpPost]
 [ValidateAntiForgeryToken]
      public ActionResult Restore(int id)
  {
            Course course = db.Course.Find(id);
  if (course != null && course.IsDeleted)
  {
     // Restaurar: marcar como no eliminado
        course.IsDeleted = false;
      db.Entry(course).State = EntityState.Modified;
                db.SaveChanges();
         TempData["SuccessMessage"] = "Curso restaurado exitosamente.";
      }
            return RedirectToAction("Recycle");
        }

        // POST: Courses/PermanentDelete/5
    [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult PermanentDelete(int id)
        {
 Course course = db.Course.Find(id);
    if (course != null && course.IsDeleted)
            {
   // Eliminación física permanente
            db.Course.Remove(course);
        db.SaveChanges();
                TempData["SuccessMessage"] = "Curso eliminado permanentemente.";
   }
            return RedirectToAction("Recycle");
  }

        // GET: Courses/Details/5
        public ActionResult Details(int? id)
        {
   if (id == null)
   {
       return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
    }
   Course course = db.Course.Find(id);
    if (course == null || course.IsDeleted)
 {
                return HttpNotFound();
 }
            return View(course);
        }

        // GET: Courses/Create
        public ActionResult Create()
        {
  return View();
        }

        // POST: Courses/Create
     [HttpPost]
 [ValidateAntiForgeryToken]
 public ActionResult Create([Bind(Include = "CourseID,Title,Credits")] Course course)
        {
   if (ModelState.IsValid)
    {
                course.IsDeleted = false; // Por defecto no eliminado
          db.Course.Add(course);
             db.SaveChanges();
          return RedirectToAction("Index");
            }

         return View(course);
     }

        // GET: Courses/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
      return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Course course = db.Course.Find(id);
            if (course == null || course.IsDeleted)
   {
 return HttpNotFound();
      }
   return View(course);
        }

        // POST: Courses/Edit/5
  [HttpPost]
        [ValidateAntiForgeryToken]
 public ActionResult Edit([Bind(Include = "CourseID,Title,Credits,IsDeleted")] Course course)
        {
  if (ModelState.IsValid)
  {
     db.Entry(course).State = EntityState.Modified;
        db.SaveChanges();
       return RedirectToAction("Index");
 }
            return View(course);
     }

      // GET: Courses/Delete/5
    public ActionResult Delete(int? id)
        {
            if (id == null)
        {
    return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
    }
          Course course = db.Course.Find(id);
        if (course == null || course.IsDeleted)
            {
        return HttpNotFound();
      }
          return View(course);
        }

  // POST: Courses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
      Course course = db.Course.Find(id);
   if (course != null)
            {
    // Eliminación lógica: solo marcamos como eliminado
   course.IsDeleted = true;
     db.Entry(course).State = EntityState.Modified;
                db.SaveChanges();
            TempData["SuccessMessage"] = "Curso movido a la papelera.";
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
