using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebAppEmp_EF.Controllers
{
    public class HomeController : Controller
    {
        private dbEmp_MgtEntities db = new dbEmp_MgtEntities();
        public ActionResult EmpIndex()
        {
            dbEmp_MgtEntities scaff = new dbEmp_MgtEntities();
            IEnumerable Emp = scaff.Employees;
            return View(Emp);
        }
        [HttpPost]
        public ActionResult Create(Employee emp)
        {
            if (ModelState.IsValid)
            {
                db.Employees.Add(emp);
                db.SaveChanges();
                return RedirectToAction("EmpIndex");
            }
            return View(emp);
        }
        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }
        public ActionResult Edit(int id)
        {
            var emp = db.Employees.Find(id);
            return View(emp);
        }
        [HttpPost]
        public ActionResult Edit(Employee emp)
        {
            if (ModelState.IsValid)
            {
                db.Entry(emp).State = (System.Data.Entity.EntityState)EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("EmpIndex");
            }
            return View(emp);
        }
        public ActionResult Delete(int id)
        {
            var emp = db.Employees.Find(id);
            return View(emp);
        }

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(int id)
        {
            var emp = db.Employees.Find(id);
            db.Employees.Remove(emp);
            db.SaveChanges();
            return RedirectToAction("EmpIndex");
        }

    }
}