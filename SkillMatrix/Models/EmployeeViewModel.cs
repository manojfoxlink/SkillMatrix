using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace SkillMatrix.Models
{
    public class EmployeeViewModel
    {
        public string EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public int Id { get; set; }
        public string DateofJoining { get; set; }
        public int Building { get; set; }
        public int Model { get; set; }
        public int Shift { get; set; }
        public int Project { get; set; }
        public int Line { get; set; }
        public int WeekOff { get; set; }
        public DataTable dtReports { get; set; }
        public List<string> ExportTypes { get; set; }
        public string ExportType { get; set; }

        public List<DOB.Building> Buildings { get; set; }
        public List<DOB.Model> Models { get; set; }
        public List<DOB.Shift> Shifts { get; set; }
        public List<DOB.Project> Projects { get; set; }
        public List<DOB.Line> Lines { get; set; }
        public List<DOB.WeekOff> WeekOffs { get; set; }
        public List<DOB.Section> Sections { get; set; }
        public string ProfilePicture { get; set; }
    }
}