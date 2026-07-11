using EmpMgt_WebApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Mvc;

namespace EmpMgt_WebApp.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Form(int EmpId)
        {
            DALEmp dalEmp = new DALEmp();
            if (EmpId == 0)
            {
                Employee emp = new Employee();
                //emp = null;
                emp.EmpId = 0;
                emp.EmpName = null;
                emp.MobNo = null;
                emp.Dob = null;
                return View(emp);
            }
            return View(dalEmp.getEmp(EmpId)[0]);
        }
        [HttpGet()]
        [Route("Home/GetEmployeeDetail")]
        public JsonResult GetEmployeeDetail(int EmpId)
        {
            try
            {
                DALEmp employee = new DALEmp();
                List<Employee> employees = new List<Employee>();
                /*var employees = new List<Employee>
                {
                   new Employee {EmpId=1, EmpName="Shrey"},
                   new Employee {EmpId=2, EmpName="Meet"}

                };*/
                employees = employee.getEmp(EmpId);
                return Json(employees, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(ex.InnerException);
            }
        }

        [HttpPost()]
        [Route("Home/SaveEmployeeDetail")]
        public JsonResult SaveEmployeeDetail(EmpData emp)
        {
            int ret = 0;
            DALEmp employee = new DALEmp();
            try
            {
                ret = employee.SaveEmp(emp);


                return Json(ret, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(ex.InnerException);
            }
        }
        [HttpGet()]
        [Route("Home/GetDeptartmnetName")]
        public JsonResult GetDeptartmnetName()
        {
            try
            {
                DALEmp DALDept = new DALEmp();
                List<Department> Dept = new List<Department>();             
                Dept = DALDept.GetDept();
                return Json(Dept, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("Home/DelEmployeeDetail")]
        public void DelEmployeeDetail(int Empid)
        {
            DALEmp dal = new DALEmp();
            dal.DeleteEmployee(Empid);
            /*return RedirectToAction("/Home/Index"); // or wherever you want to go after deletion*/
        }
    }
}