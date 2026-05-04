using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DOB;

namespace DBL
{
    public  class Employee
    {
        EmployeeDAL _objEmployee = new EmployeeDAL();
        public DataSet GetEmployeeDetails(string employeeid)
        {

            return _objEmployee.GetEmployeeDetails(employeeid);

        }
        public int UpsertEmployee(DOB.Employee emp, string type)
        {

            return _objEmployee.UpsertEmployee(emp, type);

        }
        public DataTable SearchForEmployee(string empNumber, string empName)
        {
            return _objEmployee.SearchForEmployee(empNumber, empName);
        }

        public List<Menus> GetMenus()
        {
            return _objEmployee.GetMenus();
        }
        public DOB.Employee SearchForEmpMenu(string username)
        {
            return _objEmployee.SearchForEmpMenu(username);
        }

        public string AssignMenus(Menus menus, string empNumber)
        {
            string ret = string.Empty;
            try
            {
                if (_objEmployee.AssignMenus(menus, empNumber))
                {
                    ret = "Assigned Menus to Employee(" + empNumber + ") Succesfully. Please search again to check";
                }

            }
            catch (Exception ex)
            {
                ret = ex.Message;
            }
            return ret;
        }
    }
}
