using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOB
{
    public class SkillGroup
    {
        public int SkillGroupId { get; set; }
        public string SkillGroupName { get; set; }
        public string CreatedBy { get; set; }
        public int PriorityId { get; set; }
        public int WorkStageId { get; set; }
        public string WorkStageName { get; set; }   
        

        public List<Building> Buildings { get; set; }
        public List<Model> Models { get; set; }
        public List<Shift> Shifts { get; set; }
        public List<Project> Projects { get; set; }
        public List<Line> Lines { get; set; }
        public List<WeekOff> WeekOffs { get; set; }
        public string DateOfJoining {  get; set; }  


    }
    public class SkillEmployee
    {
        public int Id { get; set; }
        public string EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string DateofJoining { get; set; }
        public int Building { get; set; }
        public int Model { get; set; }
        public int Shift { get; set; }
        public int Project { get; set; }
        public int Line { get; set; }
        public int WeekOff { get; set; }
       public string FilePath { get; set; }
        public string CreatedBy { get; set; }
    }
    public class  SkillGroups
    {
        public int SkillGroupId { get; set; }
        public string SkillGroupName { get; set;}
    }
    public class WorkStage
    {
        public int WorkStageId { get; set; }
        public string WorkStageName { get; set; }
        public int SkillGroupId { get; set; }   
        public int PriotityId {  get; set; }    
        public string CreatedBy { get; set; }   
    }
    public class Priority
    {
        public int PriorityId { get; set; } 
        public string PriorityName { get; set; }    
    }

    public class ProjectModel
    {
        public int  ProjectModelId { get; set; }
        public string ProjectModelName { get; set; }
        public string CreatedBy { get; set; }

    }
    public class Skill
    {
        public int SkillId { get; set; }
        public string Skills { get; set; }
    }
    public class Hour
    {
        public int HourId { get; set; }

        public string Hours { get; set; }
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
    public class Module
    {
        public int ModuleId { get; set; }

        public string ModuleName { get; set; }
    }
    public class Stage
    {
        public int StagesId { get; set; }

        public string StageName { get; set; }
    }
    public class Station
    {
        public int StationId { get; set; }

        public string StationName { get; set; }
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
    public class Section
    {
        public int SectionId { get; set; }
        public string SectionName { get; set; }
    }
}
