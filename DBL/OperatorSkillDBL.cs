using DAL;
using DOB;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Shapes;

namespace DBL
{
    public  class OperatorSkillDBL
    {
        OperatorSkillDAL _operatorSkillDAL = new OperatorSkillDAL();

        public DataTable GetOperatorSkillsEntryForm(string EmployeeId,string Type)
        {
            return _operatorSkillDAL.GetOperatorSkillsEntryForm(EmployeeId,Type);
        }

        public int InsertOperatorSkillDetails(string EmployeeId,int SkillGroupId,int WorkStageId, string Trainer,int Output,int Fails,int Failure,int Skills,string DateOfTraining,float Hours,string CreatedBy,int ProjectModelId)
        {
            return _operatorSkillDAL.InsertOperatorSkillDetails(EmployeeId, SkillGroupId, WorkStageId,Trainer,Output,Fails,Failure,Skills,DateOfTraining,Hours,CreatedBy, ProjectModelId);
        }
        public DataTable GetOperatorSkills(string EmployeeId,string ProjectModel)
        {
            return _operatorSkillDAL.GetOperatorSkills(EmployeeId, ProjectModel);
        }
        public DataTable GetOperatorSkillsByGroupId(int Id)
        {
            return _operatorSkillDAL.GetOperatorSkillsByGroupId(Id);
        }
        public List<DOB.Line> GetLines()
        {
            return _operatorSkillDAL.GetLines();
        }
        public List<DOB.Building> GetBuildings()
        {
            return _operatorSkillDAL.GetBuildings();
        }
        public List<DOB.Project> GetProjects()
        {
            return _operatorSkillDAL.GetProjects();
        }
        public List<DOB.Section> GetSection()
        {
            return _operatorSkillDAL.GetSection();
        }
            public List<DOB.Model> GetModels()
        {
            return _operatorSkillDAL.GetModels();
        }
        public List<DOB.Station> GetStation()
        {
            try
            {
                return _operatorSkillDAL.GetStation();
            }
            catch (Exception)
            {

                throw;
            }
        }
        public List<DOB.Module> GetModules()
        {
            try
            {
                return _operatorSkillDAL.GetModules();
            }
            catch (Exception)
            {

                throw;
            }
        }
        public List<DOB.Shift> GetShifts()
        {
            return _operatorSkillDAL.GetShifts();
        }
        public List<DOB.WeekOff> GetWeekOffs()
        {
            return _operatorSkillDAL.GetWeekOffs(); 
        }
        public int UpdateOperatorSkills(DOB.SkillEmployee skillGroup)
        {
            return _operatorSkillDAL.UpdateTeamEmployee(skillGroup);
        }
        //public int InsertModelManPower(int SkillGroupId, int WorkStageId, int BuildingId, int LineId, int ProjectModelId, int HeadCount, string Section, int SerialNumber, int ReaderId, string CreatedBy)
        //{
        //    return _operatorSkillDAL.InsertModelManPower(SkillGroupId, WorkStageId, BuildingId, LineId, ProjectModelId, HeadCount, Section, SerialNumber, ReaderId, CreatedBy);
        //}
        public DataTable GetModelManPower(int BuildingId, int LineId, int ProjectModelId)
        {
            return _operatorSkillDAL.GetModelManPower(BuildingId, LineId, ProjectModelId);
        }
       public int InsertModelManPower(int BuildingId,int LineId, int MappingId, int HeadCount, string Section, int SerialNumber, int ReaderId, string CreatedBy)
        {
            return _operatorSkillDAL.InsertModelManPower(BuildingId, LineId, MappingId, HeadCount, Section, SerialNumber, ReaderId, CreatedBy);
        }
    }
}
