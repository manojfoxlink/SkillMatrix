using DOB;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Shapes;

namespace DAL
{
    public class MasterDAL
    {
        DBClass _dbClass;
        public MasterDAL()
        {
            _dbClass = DBClass.GetInstance();
        }
        public int InsertSkillGroup(SkillGroup SkillGroup,string Flag)
        {
            int result = 0;
            SqlParameter[] sp =
            {
                new SqlParameter("@SkillGroupName",SkillGroup.SkillGroupName),
                new SqlParameter("@SkillGroupId",SkillGroup.SkillGroupId),
                new SqlParameter("@CreatedBy",SkillGroup.CreatedBy),
                new SqlParameter("@Flag",Flag)
                
            };
            result = _dbClass.ExecuteNonQueryWithParameter("InsUpDeSkillGroup", sp);

            return result;
        }
        public int InsertWorkStage(WorkStage WorkStage,string Flag)
        {
            int result = 0;
            SqlParameter[] sp =
            {
                new SqlParameter("@WorkStageId",WorkStage.WorkStageId),
                new SqlParameter("@WorkStageName",WorkStage.WorkStageName),
                new SqlParameter("@SkillGroupId",WorkStage.SkillGroupId),
                new SqlParameter("@PriorityId",WorkStage.PriotityId),
                new SqlParameter("@CreatedBy",WorkStage.CreatedBy),
                new SqlParameter("@Flag",Flag)

            };
            result = _dbClass.ExecuteNonQueryWithParameter("InsUpDeWorkStage", sp);

            return result;  
        }
        public List<SkillGroup> GetSkillGroup()
        {
            List<SkillGroup> ListSkill= new List<SkillGroup>();
            try
            {

                DataTable dt = _dbClass.ExecuteQueryForDataTable("GetSkillGroup");
                foreach (DataRow dr in dt.Rows)
                {
                    ListSkill.Add(new SkillGroup { SkillGroupId = Convert.ToInt32(dr[0]), SkillGroupName = dr[1].ToString() });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return ListSkill;
        }
        public List<Skill> GetSkills()
        {
            List<Skill> ListSkill= new List<Skill>();
            try
            {
                DataTable dt = _dbClass.ExecuteQueryForDataTable("GetSkills");
                foreach(DataRow dr in dt.Rows)
                {
                    ListSkill.Add(new Skill { SkillId = Convert.ToInt32(dr[0]),Skills=dr[1].ToString() });  
                }
            }
            catch (Exception)
            {

                throw;
            }
            return ListSkill;   
        }
        public List<Hour>  GetHours()
        {
            List<Hour> ListHour= new List<Hour>();
            try
            {
                DataTable dt = _dbClass.ExecuteQueryForDataTable("GetHour");
                foreach(DataRow dr in dt.Rows)
                {
                    ListHour.Add(new Hour {HourId = Convert.ToInt32(dr[0]),Hours = dr[1].ToString() }); 
                        
                }
                
            }
            catch (Exception)
            {

                throw;
            }
            return ListHour;    
        }
        public List<WorkStage> GetWorkStage()
        {
            List<WorkStage> ListStage = new List<WorkStage> ();
            try
            {
                DataTable dt = _dbClass.ExecuteQueryForDataTable("GetWorkStage");
                foreach(DataRow dr in dt.Rows)
                {
                    ListStage.Add(new WorkStage { WorkStageId = Convert.ToInt32(dr[0]), WorkStageName = dr[1].ToString() });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return ListStage;   
        }
        public List<Priority> GetPriority()
        {
            List<Priority> ListPriority = new List<Priority>();
            try
            {
                DataTable dt = _dbClass.ExecuteQueryForDataTable("GetPriority");
                foreach(DataRow dr in dt.Rows)
                {
                    ListPriority.Add(new Priority { PriorityId = Convert.ToInt32(dr[0]), PriorityName = dr[1].ToString() });
                }
            }
            catch (Exception)
            {

                throw;
            }
            return ListPriority;    
        }

        public List<ProjectModel> GetProjectModel()
        {
            List<ProjectModel> ListProjectModel = new List<ProjectModel>();
            try
            {
                DataTable dt = _dbClass.ExecuteQueryForDataTable("GetProjectModel");
                foreach (DataRow dr in dt.Rows)
                {
                    ListProjectModel.Add(new ProjectModel { ProjectModelId = Convert.ToInt32(dr[0]), ProjectModelName = dr[1].ToString() });
                }

            }
            catch (Exception)
            {

                throw;
            }
            return ListProjectModel;
        }
        public int InsertProjectModel(ProjectModel ProjectModel,string Flag) 
        {

            int result = 0;
            SqlParameter[] sp =
            {
                new SqlParameter("@ProjectModelId",ProjectModel.ProjectModelId),
                new SqlParameter("@ProjectModelName",ProjectModel.ProjectModelName),
                new SqlParameter("@CreatedBy",ProjectModel.CreatedBy),
                new SqlParameter("@Flag",Flag)


            };
            result = _dbClass.ExecuteNonQueryWithParameter("InsUpDeProjectModel", sp);

            return result;  
        }
        public int InsertMapping(int SkillGroupId,int WorkStageId,int ProjectModelId,string CreatedBy)
        {
            int result = 0;
            SqlParameter[] sp =
            {
                new SqlParameter("@SkillGroupId",SkillGroupId),
                new SqlParameter("@WorkStageId",WorkStageId),
                new SqlParameter("@ProjectModelId",ProjectModelId),
                new SqlParameter("@CreatedBy",CreatedBy),

            };
            result = _dbClass.ExecuteNonQueryWithParameter("InsertMapping", sp);
            return result;  
                
        }

        public DataTable GetSkillMappingData(int ProjectModelId)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] SP =
                {
                    new SqlParameter("@ProjectModelId",ProjectModelId),

                };
                dt = _dbClass.ExecuteProcedureWithParameterForDataTable("GetSkillMappingData",SP);
            }
            catch (Exception)
            {

                throw;
            }
            return dt;  
        }
        public DataTable GetSkillsByGroupId(int SkillGroupId)
        {

            DataTable dtSkill = new DataTable();
            try
            {
                SqlParameter[] parameters =
                {
                    new SqlParameter("@SkillGroupId",SkillGroupId)

                };
                dtSkill = _dbClass.ExecuteProcedureWithParameterForDataTable("GetSkillsByGroupId", parameters);
            }
            catch (Exception)
            {

                throw;
            }
            return dtSkill;
        }
        public DataTable GetOperatorSkillDetails(string EmployeeId,int SkillGroupId,int WorkStageId)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] SP = 
                {
                 
                    new SqlParameter("@EmployeeId",EmployeeId),
                    new SqlParameter("@SkillGroupId",SkillGroupId),
                    new SqlParameter("@WorkStageId",WorkStageId)
                };
                dt = _dbClass.ExecuteProcedureWithParameterForDataTable("GetOperatorSkillDetails", SP);
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }
        public DataTable GetOperatorSkillsReport()
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] SP =
                {
                    

                };
                dt = _dbClass.ExecuteProcedureWithParameterForDataTable("GetOperatorSkillsReport", SP);
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }
        public DataTable GetModelManPower(int BuildingId,int LineId,int ProjectModelId)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] sp =
                {
                    new SqlParameter("@BuildingId",BuildingId),
                    new SqlParameter("@LineId",LineId),
                    new SqlParameter("@ProjectModelId",ProjectModelId),

                };
                dt = _dbClass.ExecuteProcedureWithParameterForDataTable("GetModelManPower", sp);
            }
            catch (Exception)
            {

                throw;
            }
            return dt;  
        }
        public int InsertOperatorBulkUpload(DataTable dtEmpList, string EmpNumber)
        {
            int result = 0;
            try
            {
                SqlParameter[] sp =
             {
                    new SqlParameter("@OperatorSkillsEntryFormList",dtEmpList),
                    new SqlParameter("@CreatedBy",EmpNumber),
                 

                };
                result = _dbClass.ExecuteNonQueryWithParameter("InsertOperatorBulkUpload", sp);
            }
            catch (Exception)
            {

                throw;
            }
            return result;
        }
        public int InsertMultiSkillBulkUpload(DataTable dtEmpMultiSkillsList, string EmpNumber)
        {
            int result = 0;
            try
            {
                SqlParameter[] sp =
             {
                    new SqlParameter("@MultiSkills",dtEmpMultiSkillsList),
                    new SqlParameter("@CreatedBy",EmpNumber),


                };
                result = _dbClass.ExecuteNonQueryWithParameter("InsertMultiSkillBulkUpload", sp);
            }
            catch (Exception)
            {

                throw;
            }
            return result;
        }

        public int InsertMultiSkill(MultiSkill obj)
        {
            int result = 0;
            try
            {
                SqlParameter[] sp =
             {
            new SqlParameter("@EmpNumber",obj.EmpNumber),
            new SqlParameter("@DateofJoining",obj.DateofJoining),
            new SqlParameter("@SkillGroupId",obj.SkillGroupId),
            new SqlParameter("@WorkStageId",obj.WorkStageId),
            new SqlParameter("@ProjectModelId",obj.ProjectModelId),
            new SqlParameter("@CycleTime",obj.CycleTime),
            new SqlParameter("@SopProcess",obj.SopProcess),
            new SqlParameter("@WorkQuality",obj.WorkQuality),
            new SqlParameter("@StarValue",obj.StarValue),
            new SqlParameter("@PrimaryStage",obj.PrimaryStage),
            new SqlParameter("@ScoreEvualation",obj.ScoreEvualation),
            //new SqlParameter("@Project",obj.Project),
            //new SqlParameter("@Model",obj.Model),
            //new SqlParameter("@Line",obj.Line),
            //new SqlParameter("@Shift",obj.Shift),
            //new SqlParameter("@WeekOff",obj.WeekOff),
            //new SqlParameter("@FilePath",obj.FilePath),
            new SqlParameter("@CreatedBy",obj.CreatedBy),
        };
                result = _dbClass.ExecuteNonQueryWithParameter("[dbo].[InsertMultiSkill]", sp);
            }
            catch (Exception)
            {

                throw;
            }
            return result;
        }

        public DataTable GetWorkStagebySkillGroup(int SkillGroupId)
        {
            DataTable dt = new DataTable();

            try
            {
                SqlParameter[] sqlparams = {
                                          new SqlParameter("@SkillGroupId",SkillGroupId)
                                       };
                dt = _dbClass.ExecuteProcedureWithParameterForDataTable("GetWorkStagebySkillGroup", sqlparams);

            }
            catch (Exception)
            {

                throw;
            }
            return dt;

        }

        public DataTable LiveLineOperatorDetails()
        {
            DataTable dt = new DataTable();
            try
            {

                dt = _dbClass.ExecuteQueryForDataTable("[dbo].[Rtp_LiveLineOperatorDetails]");
            }
            catch (Exception)
            {

                throw;
            }
            return dt;
        }
    }
}
