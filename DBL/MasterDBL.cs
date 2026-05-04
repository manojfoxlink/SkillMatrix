using DAL;
using DOB;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;



namespace DBL
{
    public class MasterDBL
    {
        MasterDAL _masterDAL = new MasterDAL();
        public int InsertSkillGroup(DOB.SkillGroup SkillGroup, string Flag)
        {
            return _masterDAL.InsertSkillGroup(SkillGroup, Flag);
        }
        public int InsertWorkStage(DOB.WorkStage WorkStage, string Flag)
        {
            return _masterDAL.InsertWorkStage(WorkStage, Flag);
        }
        public List<SkillGroup> GetSkillGroup()
        {

            return _masterDAL.GetSkillGroup();
        }
        public List<Skill> GetSkills()
        {
            return _masterDAL.GetSkills();
        }
        public List<Hour> GetHour()
        {
            return _masterDAL.GetHours();
        }
        public List<WorkStage> GetWorkStage()
        {
            return _masterDAL.GetWorkStage();
        }
        public List<Priority> GetPriority()
        {
            return _masterDAL.GetPriority();
        }
        public List<ProjectModel> GetProjectModel()
        {
            return _masterDAL.GetProjectModel();
        }


        public int InsertProjectModel(DOB.ProjectModel ProjectModel, String Flag)
        {
            return _masterDAL.InsertProjectModel(ProjectModel, Flag);
        }
        public int InsertMapping(int SkillGroupId, int WorkStageId, int ProjectModelId, string CreatedBy)
        {
            return _masterDAL.InsertMapping(SkillGroupId, WorkStageId, ProjectModelId, CreatedBy);
        }

        public DataTable GetSkillMappingData(int ProjectModelId)
        {
            return _masterDAL.GetSkillMappingData(ProjectModelId);
        }

        public void generateReports(DataTable rfcDetails, out byte[] rendered, out string mini, string ReportName, string ReportFormate)
        {
            LocalReport lr = new LocalReport();
            string path = Path.Combine(HttpContext.Current.Server.MapPath("~/Reports"), ReportName);
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }


            ReportDataSource rd = new ReportDataSource("DataSet1", rfcDetails);
            lr.DataSources.Add(rd);
            string reportType = ReportFormate;
            string mimeType;
            string encoding;
            string fileNameExtension;
            string deviceInfo = "<DeviceInfo>" + "<OutputForma>" + ReportFormate + "</OutputForma>" +
                //"<PageWidth>11in</PageWidth>" +
                //"<PageHeight>11in</PageHeight>" +
                //"<MarginTop>0.5in</MarginTop>" +
                //"<MarginRight>2.1in</MarginRight>" +
                //"<MarginBottom>2.5in</MarginBottom>o.5in" +
                "</DeviceInfo>";
            Warning[] warning;
            string[] streams;
            byte[] renderedBytes;
            renderedBytes = lr.Render(
                reportType,
                deviceInfo,
                out mimeType,
                out encoding,
                out fileNameExtension,
                out streams,

                out warning
                );
            rendered = renderedBytes;
            mini = mimeType;
        }
        public DataTable GetSkillsByGroupId(int SkillGroupId)
        {
            return _masterDAL.GetSkillsByGroupId(SkillGroupId);
        }
        public DataTable GetOperatorSkillDetails(string EmployeeId, int SkillGroupId, int WorkStageId)
        {
            return _masterDAL.GetOperatorSkillDetails(EmployeeId, SkillGroupId, WorkStageId);
        }
        public DataTable GetOperatorSkillsReport()
        {
            return _masterDAL.GetOperatorSkillsReport();

        }
        public DataTable GetModelManPower(int BuildingId, int LineId, int ProjectModelId)
        {
            return _masterDAL.GetModelManPower(BuildingId, LineId, ProjectModelId);
        }
        public int InsertOperatorBulkUpload(DataTable  dt,string EmpNumber)
        {
            return _masterDAL.InsertOperatorBulkUpload(dt, EmpNumber);
        }
        public int InsertMultiSkillBulkUpload(DataTable dt, string EmpNumber)
        {
            return _masterDAL.InsertMultiSkillBulkUpload(dt, EmpNumber);
        }
        public DataTable LiveLineOperatorDetails()
        {
            return _masterDAL.LiveLineOperatorDetails();
        }

        public int InsertMultiSkill(MultiSkill obj)
        {
            try
            {
                return _masterDAL.InsertMultiSkill(obj);
            }
            catch (Exception)
            {

                throw;
            }
        }
        public DataTable GetWorkStagebySkillGroup(int SkillGroupId)
        {
            try
            {
                return _masterDAL.GetWorkStagebySkillGroup(SkillGroupId);
            }
            catch (Exception)
            {

                throw;
            }
        }

    }
}
