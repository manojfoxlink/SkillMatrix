using DOB;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using DOB;
using System.Data;
namespace SkillMatrix.Models
{
    public class MasterViewModel
    {
      
        public string SkillGroupName { get; set; }
        public string CreatedBy { get; set; }

         public string WorkStageName {  get; set; }
        public int SkillGroupId { get; set; }
        public int PriorityId { get; set; }
        public string ProjectModelName {  get; set; }
        public int WorkStageId { get; set; }    
        public int ProjectModelId { get; set; }

        public DataTable dtReports { get; set; }
        public List<string> ExportTypes { get; set; }
        public string ExportType { get; set; }


        //public List<SkillGroup> SkillGroups { get; set; }   
        public List<DOB.SkillGroup> SkillGroups { get; set; }
        public List<DOB.WorkStage> WorkStages { get; set; }
        public List<DOB.Priority> priorities { get; set; }

        public List<DOB.ProjectModel> ProjectModels { get; set; }   




       
    }
    public class WorkStage
    {
        public int WorkStageId {  get; set; }
        public string WorkStageName { get; set;}
    }
    public class Priority
    {
        public int PriorityId { get; set; }
        public string priorityName { get; set; }
    }
    public class SkillGroup
    {
        public int SkillGroupId { get; set; }
        public string SkillGroupName { get; set; }
    }
    public class ProjectModel
    {
        public int ProjectModelId { get; set; }
        public string ProjectModelName { get; set; }
    }

    public class MultiSkillModelView
    {
        //public DateTime DateofJoining { get; set; } 
        public string CycleTime { get; set; }

        public string SopProcess { get; set; }

        public string WorkQuality { get; set; }

        //public int SkillGroupId { get; set; }

        //public int WorkStageId { get; set; }

        public string StarValue { get; set; }
        public bool PrimaryStage { get; set; }

        public int SkillGroupId { get; set; }

        public List<DOB.SkillGroup> SkillGroups { get; set; }
        public int WorkStageId { get; set; }

        public List<DOB.WorkStage> WorkStages { get; set; }

        public int ProjectModelId { get; set; }

        public List<DOB.ProjectModel> ProjectModels { get; set; }

        public string EmpNumber { get; set; }

        public string ScoreEvualation { get; set; }

        public string EmployeeName { get; set; }

        public string DateofJoining { get; set; }

        public int Building { get; set; }

        public int Project { get; set; }

        public List<DOB.Project> Projects { get; set; }

        public int Model { get; set; }

        public List<DOB.Model> Models { get; set; }

        public int Line { get; set; }

        public List<DOB.Line> Lines { get; set; }

        public int StationId { get; set; }

        public List<DOB.Station> Stations { get; set; }

        public int ModuleId { get; set; }

        public List<DOB.Module> Modules { get; set; }

        public int StagesId { get; set; }

        public List<DOB.Stage> stages { get; set; }

        public int Shift { get; set; }

        public List<DOB.Shift> Shifts { get; set; }

        public int WeekOff { get; set; }

        public List<DOB.WeekOff> WeekOffs { get; set; }

        public string FilePath { get; set; }
    }
}