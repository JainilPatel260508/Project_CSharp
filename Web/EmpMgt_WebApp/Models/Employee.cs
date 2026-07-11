using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EmpMgt_WebApp.Models
{
    public class Employee
    {
        public int EmpId { get; set; }
        public string EmpName { get; set; }
        public string Dob { get; set; }
        public string MobNo { get; set; }
        public string DeptName { get; set; }
    }
    public class EmpData
    {
        public int EmpId { get; set; }
        public string EmpName { get; set; }
        public string Dob { get; set; }
        public int DeptId { get; set; }
        public string MobNo { get; set; }
    }
    public class Department
    {
        public short id { get; set; }
        public string DeptName { get; set; }
    }

}