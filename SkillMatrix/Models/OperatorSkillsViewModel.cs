using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Windows.Resources;

namespace SkillMatrix.Models
{
    public class OperatorSkillsViewModel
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
       
        public int MappingId { get; set; }

        public int BuildingId { get; set; }
        public string BuildingName { get; set; }
        public int LineId { get; set; }

        public string LineName { get; set; }
        public DataTable LiveLine { get; set; }


        public DataTable dtemployee {  get; set; }
        public DataTable dtskills { get; set; }
        public DataTable dtmodel { get; set; }
        public DataTable dtdataTable { get; set; }    
     

        public DataTable dtoperatorskills { get; set; } 
        public string CreatedBy { get; set; }

        public List<DOB.Building> Buildings { get; set; }
        public List<DOB.Model> Models { get; set; }
        public List<DOB.Shift> Shifts { get; set; }
        public List<DOB.Project> Projects { get; set; }
        public List<DOB.Line> Lines { get; set; }
        public List<DOB.WeekOff> WeekOffs { get; set; }

        public List<DOB.Section> Sections { get; set; }
        public List<DOB.SkillGroup> SkillGroups { get; set; }
        public List<DOB.WorkStage> WorkStages { get; set; }
       

        public List<DOB.ProjectModel> ProjectModels { get; set; }

        public int SkillGroupId { get; set; }
        public string SkillGroupName {  get; set; } 
        public int WorkStageId { get; set; }
        public string WorkStageName { get; set; }   
        public string Trainer { get; set; }
        public int Output { get; set; }
        public int Fails { get; set; }
        public int Failure { get; set; }
        


        public List<DOB.Skill> Skills { get; set; }
        public string DateOfTraining { get; set; }
        public List<DOB.Hour> Hours { get; set; }

        public int HeadCount { get; set; }
        public String Section {  get; set; }
        public int SerialNumber { get; set; }
        public int ReaderId { get; set; }   
        public ManPowerList[]ManPowerLists { get; set; }

        public DataTable dtreport { get; set; }
        public List<string> ExportTypes { get; set; }
        public string ExportType { get; set; }


    }
    public class Project
    {
        public int ProjectId { get; set; }
        public string ProjectName { get; set; }

    }
    public class Building
    {
        public int BuildingId { get; set; }
        public string BuildingName { get; set; }
    }
    public class Model
    {
        public int ModelId { get; set; }
        public string ModelName { get; set; }
    }
    public class Line
    {
        public int LineId { get; set; }

        public string LineName { get; set; }
    }
    public class WeekOff
    {
        public int WeekOffId { get; set; }
        public string WeekOffName { get; set; }
    }
    public class Shift
    {
        public int ShiftId { get; set; }
        public string ShiftName { get; set; }
    }
    public class Skill
    {
        public int SkillId { get; set; }
        public string Skills { get; set; }
    }
    public class Hours
    {
        public int HoursId { get; set; }
        public decimal Hour { get; set; }
    }
    public class ManPowerList
    {
        public int MappingId { get; set; }
        public int HeadCount { get; set; }
        public string Section { get;set; }
        public int ReaderId { get; set; }
        public int SerialNumber { get; set; }
    }

}