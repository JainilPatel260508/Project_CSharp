using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;

namespace EmpMst.DAL
{

    public class dbDAL
    {
        string c_emp, cemp;
        SqlConnection cnn;
        SqlCommand cmd;
        SqlDataAdapter da;

        public dbDAL()
        {
            cemp = ConfigurationManager.AppSettings["cnnemp"];
            //c_emp = ConfigurationManager.ConnectionStrings["cnn_emp"].ToString();
        }

        private void openCnn()
        {
            cnn = new SqlConnection(cemp);
            cnn.Open();
        }

        public DataTable getdata()
        {
            DataTable dt = new DataTable();
            try
            {
                openCnn();
                cmd = new SqlCommand();
                cmd.Connection = cnn;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "Select EmpId, EmpName, Dob,MobNo,DeptId from Employee";
                da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            finally
            {
                cnn.Close();
            }
            return dt;
        }
        public int ExeEmp(String sql)
        {
            openCnn();
            int res = 0;
            try
            {
                cmd = new SqlCommand();
                cmd.Connection = cnn;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = sql;
                res = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            finally
            {
                cnn.Close();
            }
            return res;
        }
    }
}
