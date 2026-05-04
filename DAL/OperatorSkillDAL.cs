using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DOB;
using System.Windows.Shapes;
using System.Windows.Data;
using System.Windows.Media.Animation;
using System.Windows.Navigation;
using System.Runtime.InteropServices.WindowsRuntime;


namespace DAL
{
    public class OperatorSkillDAL
    {
        DBClass _dbClass;
        public OperatorSkillDAL()
        {
            _dbClass = DBClass.GetInstance();
        }

        public DataTable GetOperatorSkillsEntryForm(string EmployeeId ,string Type)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] SP =
                {
                    new SqlParameter("@EmployeeId",EmployeeId),


                };
                if(Type=="Skill")
                    dt = _dbClass.ExecuteProcedureWithParameterForDataTable("GetOperatorSkillsEntryForm", SP);
                else
                   dt = _dbClass.ExecuteProcedureWithParameterForDataTable1("GetOperatorSkillsEntryForm", SP);
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }
        public int InsertOperatorSkillDetails(string EmployeeId, int SkillGroupId, int WorkStageId, string Trainer, int Output, int Fails, int Failure, int Skills, string DateOfTraining, float Hours, string CreatedBy, int ProjectModelId)
        {
            int result = 0;
            SqlParameter[] sp =
            {
                new SqlParameter("@EmployeeId",EmployeeId),
                new SqlParameter("@SkillGroupId",SkillGroupId),

                new SqlParameter("@WorkStageId",WorkStageId),
                new SqlParameter("@Trainer",Trainer),

                new SqlParameter("@Output",Output),
                new SqlParameter("@Fails",Fails),
                new SqlParameter("@Failure",Failure),
                 new SqlParameter("@Skills",Skills),
                 new SqlParameter("@DateOfTraining",DateOfTraining),

                new SqlParameter("@Hours",Hours),
                new SqlParameter("@CreatedBy",CreatedBy),
                new SqlParameter("@ProjectModelId",ProjectModelId)

            };
            result = _dbClass.ExecuteNonQueryWithParameter("InsertOperatorSkillDetails", sp);
            return result;

        }
        public DataTable GetOperatorSkills(string EmployeeId, string ProjectModel)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] SP =
                {
                    new SqlParameter("@EmployeeId",EmployeeId),
                    new SqlParameter("@Project",ProjectModel),

                };
                dt = _dbClass.ExecuteProcedureWithParameterForDataTable("GetOperatorSkills", SP);
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }
        public DataTable GetOperatorSkillsByGroupId(int Id)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] sp =
                {
                    new SqlParameter("@Id",Id)
                };
                dt = _dbClass.ExecuteProcedureWithParameterForDataTable("GeOperatorSkillsByEmployeeId", sp);
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }
        public List<DOB.Line> GetLines()
        {
            List<DOB.Line> Lines = new List<DOB.Line>();
            DataTable dt = new DataTable();
            try
            {
                
                dt = _dbClass.ExecuteQueryForDataTable("GetLines");
                foreach (DataRow dr in dt.Rows)
                {
                    Lines.Add(new DOB.Line { LineId = Convert.ToInt32(dr[0]), LineName = dr[1].ToString() });
                }

            }
            catch (Exception)
            {

                throw;
            }
            return Lines;
        }
       

        public List<DOB.Building> GetBuildings()
        {
            List<DOB.Building> buildings = new List<DOB.Building>();
            DataTable dt = new DataTable();
            try
            {
                dt = _dbClass.ExecuteQueryForDataTable("GetBuildings");
                foreach(DataRow dr in dt.Rows)
                {
                   buildings .Add(new DOB.Building {BuildingId = Convert.ToInt32(dr[0]),BuildingName = dr[1].ToString()});
                }
            }
            catch (Exception)
            {

                throw;
            }
            return buildings;

        }
        public List<DOB.Project> GetProjects()
        {
            List<DOB.Project> projects = new List<DOB.Project>();
            DataTable dt = new DataTable();
            try
            {
                dt = _dbClass.ExecuteQueryForDataTable("GetProjects");
                foreach (DataRow dr in dt.Rows)
                {
                    projects.Add(new DOB.Project { ProjectId = Convert.ToInt32(dr[0]), ProjectName = dr[1].ToString() });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return projects;
        }
        public List<DOB.Model> GetModels()
        {
            List<DOB.Model> models = new List<DOB.Model>();
            DataTable dt = new DataTable();
            try
            {
                dt = _dbClass.ExecuteQueryForDataTable("GetModels");
                foreach(DataRow dr in dt.Rows)
                {
                    models.Add(new DOB.Model {ModelId=Convert.ToInt32(dr[0]),ModelName=dr[1].ToString()});  
                }
            }
            catch (Exception)
            {

                throw;
            }
            return models;
        }
        public List<DOB.Station> GetStation()
        {
            List<DOB.Station> models = new List<DOB.Station>();
            DataTable dt = new DataTable();
            try
            {
                dt = _dbClass.ExecuteQueryForDataTable("GetStation");
                foreach (DataRow dr in dt.Rows)
                {
                    models.Add(new DOB.Station { StationId = Convert.ToInt32(dr[0]), StationName = dr[1].ToString() });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return models;
        }

        public List<DOB.Module> GetModules()
        {
            List<DOB.Module> models = new List<DOB.Module>();
            DataTable dt = new DataTable();
            try
            {
                dt = _dbClass.ExecuteQueryForDataTable("GetModules");
                foreach (DataRow dr in dt.Rows)
                {
                    models.Add(new DOB.Module { ModuleId = Convert.ToInt32(dr[0]), ModuleName = dr[1].ToString() });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return models;
        }

        public List<DOB.Shift> GetShifts()
        {
            List<DOB.Shift> shifts = new List<DOB.Shift>();
            DataTable dt = new DataTable();
            try
            {
                dt = _dbClass.ExecuteQueryForDataTable("GetShifts");
                foreach (DataRow dr in dt.Rows)
                {
                    shifts.Add(new DOB.Shift {ShiftId=Convert.ToInt32(dr[0]),ShiftName=dr[1].ToString()});
                }
            }
            catch (Exception)
            {

                throw;
            }
            return shifts;
        }
        public List<DOB.WeekOff> GetWeekOffs()
        {
            List<DOB.WeekOff> weekOffs = new List<DOB.WeekOff>();
            DataTable dt = new DataTable();
            try
            {
                dt = _dbClass.ExecuteQueryForDataTable("GetWeekoffs");
                foreach (DataRow row in dt.Rows)
                {
                    weekOffs.Add(new DOB.WeekOff { WeekOffId=Convert.ToInt32(row[0]),WeekOffName=row[1].ToString()});   
                }
            }
            catch (Exception)
            {

                throw;
            }
            return weekOffs;
        }
        public List<DOB.Section> GetSection()
        {
            List<DOB.Section> Sections = new List<DOB.Section>();
            DataTable dt = new DataTable();
            try
            {
                dt = _dbClass.ExecuteQueryForDataTable("GetSections");
                foreach (DataRow row in dt.Rows)
                {
                    Sections.Add(new DOB.Section { SectionId = Convert.ToInt32(row[0]), SectionName = row[1].ToString() });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return Sections;
        }

        public int UpdateTeamEmployee(DOB.SkillEmployee skillGroup)
        {
            int result = 0;
            try
            {
                SqlParameter[] sp =
                {
                    new SqlParameter("@Id",skillGroup.Id),
                    new SqlParameter("@EmployeeId",skillGroup.EmployeeId),
                    new SqlParameter("@EmployeeName",skillGroup.EmployeeName),
                    new SqlParameter("@Line",skillGroup.Line),
                    new SqlParameter("@Building",skillGroup.Building),
                    new SqlParameter("@Project",skillGroup.Project),
                    new SqlParameter("@Model",skillGroup.Model),
                    new SqlParameter("@Shift",skillGroup.Shift),
                    new SqlParameter("@Weekoff",skillGroup.WeekOff),
                    new SqlParameter("@DateOfJoining",skillGroup.DateofJoining),
                    new SqlParameter("@CreatedBy",skillGroup.CreatedBy),
                    new SqlParameter("@FilePath",skillGroup.FilePath),



                };
                result = _dbClass.ExecuteNonQueryWithParameter("UpdateOperatorSkills", sp);
            }
            catch (Exception)
            {

                throw;
            }
            return result;  

        }
        //public int InsertModelManPower(int SkillGroupId,int WorkStageId,int BuildingId,int LineId,int ProjectModelId,int HeadCount,string Section,int SerialNumber,int ReaderId,string CreatedBy)
        //{
        //    int result = 0;

        //    SqlParameter[] sp =
        //     {
        //        new SqlParameter("@SkillGroupId",SkillGroupId),
        //        new SqlParameter("@WorkStageId",WorkStageId),
        //        new SqlParameter("@BuildingId",BuildingId),
        //        new SqlParameter("@LineId",LineId),
        //        new SqlParameter("@ProjectModelId",ProjectModelId),
        //        new SqlParameter("@HeadCount",HeadCount),
        //        new SqlParameter("@Section",Section),
        //        new SqlParameter("@SerialNumber",SerialNumber),
        //        new SqlParameter("@ReaderId",ReaderId),
        //        new SqlParameter("@CreatedBy",CreatedBy)

        //     };
        //    result = _dbClass.ExecuteNonQueryWithParameter("InsertModelManPower", sp);
        //    return result;  
        //}
        public DataTable GetModelManPower(int BuildingId,int LineId,int ProjectModelId)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] sp =
                {
                    new SqlParameter("@BuildingId",BuildingId),
                    new SqlParameter("@LineId",LineId),
                    new SqlParameter("ProjectModelId",ProjectModelId),
                };
                dt = _dbClass.ExecuteProcedureWithParameterForDataTable("GetModelManPower",sp);
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }
        public int InsertModelManPower(int BuildingId,int LineId,int MappingId,int HeadCount,string Section,int SerialNumber,int ReaderId,string CreatedBy)
        {
            int result = 0;
            SqlParameter[] sp =
            {
                new SqlParameter("@BuildingId",BuildingId),
                new SqlParameter("@LineId",LineId),
                new SqlParameter("@MappingId",MappingId),
                new SqlParameter("@HeadCount",HeadCount),
                new SqlParameter("@Section",Section),
                new SqlParameter("@SerialNumber",SerialNumber),
                new SqlParameter("@ReaderId",ReaderId),
                new SqlParameter("@CreatedBy",CreatedBy),
            };
            result = _dbClass.ExecuteNonQueryWithParameter("InsertModelManPower", sp);
            return result;  
        }
        
    }
}
