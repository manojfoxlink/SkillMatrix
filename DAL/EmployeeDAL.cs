using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class EmployeeDAL
    { 
        DBClass _DbClass;
        public EmployeeDAL()
        {
            _DbClass = DBClass.GetInstance();

        }
        public DataSet GetEmployeeDetails(string employeeId)
        {

            //List<Employee> listEmp = new List<Employee>();
            DataSet ds = new DataSet();
            try
            {

                SqlParameter[] sqlParams =  {
                                           new SqlParameter( "@Employeeid", employeeId ),


                                       };

                ds = _DbClass.ExecuteProcedureWithParameterForDataSet("Login", sqlParams);


                if (ds.Tables.Count > 0)
                {
                    ds.Tables[0].TableName = "Employees";
                    ds.Tables[1].TableName = "Roles";
                    ds.Tables[2].TableName = "Menus";

                }
            }
            catch (Exception e)
            {
                ds = null;
                throw new Exception(e.Message);
            }

            return ds;

        }
        public int UpsertEmployee(DOB.Employee emp, string type)
        {
            //try
            //{
            SqlParameter[] sqlParams = {
                                               new SqlParameter("@EmpNumber", emp.EmployeeId),
                                               new SqlParameter("@Name", emp.EmployeeName),
                                               new SqlParameter("@Password", emp.Password),
                                               new SqlParameter("@isActive", 1),
                                               new SqlParameter("@CreatedBy", emp.CreatedBy),
                                               new SqlParameter("@RoleName", emp.RoleName),
                                               new SqlParameter("@Action", type),
                                               new SqlParameter("@ProfilePicture", emp.FilePath),
                                               new SqlParameter("@Designation", emp.Designation),

                                            };
            int result = _DbClass.ExecuteNonQueryWithParameter("UpsertEmployees", sqlParams);

            //}catch(Exception ex)
            //{
            //    throw new Exception( ex.Message );
            //}

            return result;

        }
        public DataTable SearchForEmployee(string empNum, string empName)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] sqlParams = {
                                               new SqlParameter("@EmployeeNumber", empNum),
                                               new SqlParameter("@EmpName", empName)
                                            };
                dt = _DbClass.ExecuteProcedureWithParameterForDataTable("GetEmployees", sqlParams);

            }
            catch (Exception ex)
            {

            }

            return dt;
        }
        public List<DOB.Menus> GetMenus()
        {
            DataSet ds = new DataSet();

            ds = _DbClass.ExecuteProcedureForDataSet("GetMenus");
            DOB.Menus objEmp = new DOB.Menus();
            List<DOB.Menus> MenuList = new List<DOB.Menus>();
            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                MenuList.Add(new DOB.Menus { Menu = Convert.ToString(dr["Menu"]), MenuId = Convert.ToInt32(dr["MenuId"]), ParentMenuId = Convert.ToInt32(dr["ParentMenuId"]) });
            }

            return MenuList;

        }
        public DOB.Employee SearchForEmpMenu(string username)
        {
            DataSet ds = new DataSet();
            DOB.Employee objempsearch;

            SqlParameter[] sqlParams =  {
                                           new SqlParameter( "@EmployeeNumber", username ),

                                       };
            ds = _DbClass.ExecuteProcedureWithParameterForDataSet("SearchEmployeeMenus", sqlParams);
            if (ds.Tables[0].Rows.Count > 0)
            {
                objempsearch = new DOB.Employee { EmployeeId = Convert.ToString(ds.Tables[0].Rows[0]["EmpNumber"]), EmployeeName = Convert.ToString(ds.Tables[0].Rows[0]["Name"]), RoleName = Convert.ToString(ds.Tables[0].Rows[0]["RoleName"]) };
                objempsearch.Menuss = new List<DOB.Menus>();
                if (ds.Tables.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        DOB.Menus menus = new DOB.Menus();
                        menus.MenuId = Convert.ToInt32(dr["MenuId"]);
                        menus.Menu = Convert.ToString(dr["Menu"]);
                        objempsearch.Menuss.Add(menus);
                    }
                }

                return objempsearch;
            }

            else
            {
                return null;
            }

        }
        public bool AssignMenus(DOB.Menus menus, string empNumber)
        {
            bool ret = false;



            if (menus.SelectedGroups.Length > 0)
            {
                DataTable dtMenus = new DataTable("Menus");
                dtMenus.Columns.Add("Id");
                dtMenus.Columns.Add("MenuId");
                int Uid = 1;
                foreach (int mId in menus.SelectedGroups)
                {
                    dtMenus.Rows.Add(Uid, mId);
                    Uid++;
                }
                SqlParameter[] sqlParams =  {
                                           new SqlParameter( "@EmpNumber", empNumber ),
                                           new SqlParameter( "@MenuIdList", dtMenus ),

                                       };
                _DbClass.ExecuteNonQueryWithParameter("AssignMenusToEmployee", sqlParams);


                ret = true;
            }

            return ret;
        }
    }
}
