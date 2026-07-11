using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;

namespace EmpMgt_WebApp.Models
{
    public class DALEmp
    {
        SqlConnection cnn;
        SqlCommand cmd;
        SqlDataAdapter da;
        string cemp;

        public DALEmp()
        {
            cemp = ConfigurationManager.AppSettings["cnnEmp"];
        }
        private void openCnn()
        {
            cnn = new SqlConnection(cemp);
            cnn.Open();
        }

        public List<Employee> getEmp(int EmpId)
        {
            DataTable dt = new DataTable();
            try
            {
                openCnn();
                SqlCommand cmd = new SqlCommand("usp_get_EmpDetail", cnn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmpId", EmpId);
                da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                List<Employee> employees = ConvertToEmpList(dt);
                return employees;
            }
            catch
            {
                return null;
            }
            finally
            {
                cnn.Close();
            }
        }

        public List<Employee> ConvertToEmpList(DataTable dt)
        {
            var empList = dt.AsEnumerable()
            .Select(row => new Employee
            {
                EmpId = row.Field<int>("EmpId"),
                EmpName = row.Field<string>("EmpName"),
                Dob = row.Field<string>("Dob"),
                MobNo = row.Field<string>("MobNo"),
                DeptName = row.Field<string>("DeptName")

            })
            .ToList();

            return empList;

        }
        public int SaveEmp(EmpData emp)
        {
            try
            {
                openCnn();
                SqlCommand cmd = new SqlCommand("usp_save_EmpDetail", cnn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmpId", emp.EmpId);
                cmd.Parameters.AddWithValue("@EmpName", emp.EmpName);
                cmd.Parameters.AddWithValue("@Dob", emp.Dob);
                cmd.Parameters.AddWithValue("@MobNo", emp.MobNo);
                cmd.Parameters.AddWithValue("@DeptId", emp.DeptId);
                SqlParameter outParam = new SqlParameter("@return", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(outParam);

                cmd.ExecuteNonQuery();

                // Get the output value
                int resultStatus = (int)cmd.Parameters["@return"].Value;
                return resultStatus;

            }
            catch (Exception ex)
            {
                return 0;
            }
            finally
            {
                cnn.Close();
            }
        }

        public List<Department> GetDept()
        {
            DataTable dt = new DataTable();
            try
            {
                openCnn();
                SqlCommand cmd = new SqlCommand("usp_GetDept", cnn);
                cmd.CommandType = CommandType.StoredProcedure;
                da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                List<Department> deptList = ConvertToDept(dt);
                return deptList;
            }
            catch
            {
                return null;
            }
            finally
            {
                cnn.Close();
            }
        }
        public List<Department> ConvertToDept(DataTable dt)
        {
            var deptList = dt.AsEnumerable()
            .Select(row => new Department
            {
                id = row.Field<short>("id"),
                DeptName = row.Field<string>("DeptName"),

            })
            .ToList();
            return deptList;
        }
        public int DeleteEmployee(int EmpId)
        {
            try
            {
                openCnn();
                SqlCommand cmd = new SqlCommand("usp_DeleteEmployee", cnn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmpId", EmpId);
                return (cmd.ExecuteNonQuery());
                
            }
            catch
            {
                return 0;
            }
            finally
            {
                cnn.Close();
            }
        }
    }
}