using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;

namespace DOB
{
    public  class Employee
    {
        #region Properties
        public int Id { get; set; }
        public string EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string Password { get; set; }
        public string CreatedBy { get; set; }
        public string Designation { get; set; }
        public string FilePath { get; set; }
        public string RoleId { get; set; }
        public string RoleName { get; set; }
        public bool IsActive { get; set; }
        public List<Menus> Menuss { get; set; }

       
        public DataTable dtemployee {  get; set; }

       


        #endregion


    }

    public class MultiSkill
    {
        //public DateTime DateofJoining { get; set; }
        public string ScoreEvualation { get; set; }

        public bool PrimaryStage { get; set; }

        public string EmpNumber { get; set; }

        public string CycleTime { get; set; }

        public string SopProcess { get; set; }

        public string WorkQuality { get; set; }

        public int SkillGroupId { get; set; }

        public int WorkStageId { get; set; }

        public int ProjectModelId { get; set; }

        public string StarValue { get; set; }

        public string EmployeeName { get; set; }

        public int Building { get; set; }

        public int StationId { get; set; }

        public int ModuleId { get; set; }

        public int StagesId { get; set; }

        public string DateofJoining { get; set; }

        public int Project { get; set; }

        public List<Project> Projects { get; set; }

        public int Model { get; set; }

        public List<Model> Models { get; set; }

        public int Line { get; set; }

        public List<Line> Lines { get; set; }

        public int Shift { get; set; }

        public List<Shift> Shifts { get; set; }

        public int WeekOff { get; set; }

        public List<WeekOff> WeekOffs { get; set; }

        public string FilePath { get; set; }

        public string CreatedBy { get; set; }
    }
}
