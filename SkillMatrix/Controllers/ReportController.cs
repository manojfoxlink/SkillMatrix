using DBL;
using DOB;
using log4net;
using SkillMatrix.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Mvc;
using TimeOffice.Utils;

namespace SkillMatrix.Controllers
{
    public class ReportController : Controller
    {

        private static readonly ILog Log = LogManager.GetLogger(typeof(MasterController));

        MasterDBL _objMaster = new MasterDBL();
        OperatorSkillDBL _objOperator = new OperatorSkillDBL();

        ExportTypes _exportTypes = new ExportTypes();

        // GET: Report
        public ActionResult Report()
        {
            return View();
        }

        [HttpGet]
        public ActionResult WorkStageMappedReport()
        {
            MasterViewModel model= new MasterViewModel();
            model.dtReports = new DataTable();
            model.ExportTypes = _exportTypes.GetExportTypes();
            model.ProjectModels = _objMaster.GetProjectModel();
            Session["Reports"] = model.dtReports;
            return View(model);
        }

        [HttpPost]
            public ActionResult WorkStageMappedReport(MasterViewModel model,string Command)
            {

            string EmployeeId = Session["EmpNumber"].ToString();
            switch(Command)
            {
                case "Search":
                    model.dtReports = _objMaster.GetSkillMappingData(model.ProjectModelId);
                    Session["Reports"] = model.dtReports;
                    break;
                case "Export":
                    DataTable exportData = (DataTable)Session["Reports"];

                    byte[] rendered;
                    string mini = string.Empty;
                    string ReportName = "WorkStageMappedReport.rdlc";
                    string ReportFormate = model.ExportType;
                    if (exportData != null)
                    {
                        _objMaster.generateReports(exportData, out rendered, out mini, ReportName, ReportFormate);

                        return File(rendered, mini);
                    }

                    break;

            }
            model.ProjectModels = _objMaster.GetProjectModel();
            model.ExportTypes = _exportTypes.GetExportTypes();

            return View(model);
        }
        
        [HttpGet]
        public ActionResult OperatorSkillsReport()
        {
            EmployeeViewModel viewModel = new EmployeeViewModel();

            viewModel.dtReports=new DataTable();
            viewModel.ExportTypes = _exportTypes.GetExportTypes();
            DataTable exportData=   _objMaster.GetOperatorSkillsReport();
            byte[] rendered;
            string mini = string.Empty;
            string ReportName = "OperatorSkillsReport.rdlc";
            string ReportFormate = viewModel.ExportTypes[1];
            if (exportData != null)
            {
                _objMaster.generateReports(exportData, out rendered, out mini, ReportName, ReportFormate);

                return File(rendered, mini);
            }

            return View();
        }

        [HttpPost]
        public ActionResult OperatorSkillsReport(EmployeeViewModel viewModel,string Command)
        {
            string EmployeeId = Session["EmployeeId"].ToString();
            switch (Command)
            {
                case "Search":
                    viewModel.dtReports = _objMaster.GetOperatorSkillsReport();
                    Session["Reports"] = viewModel.dtReports;
                    break;

                case "Export":

                    DataTable exportData = (DataTable)Session["Reports"];

                    byte[] rendered;
                    string mini = string.Empty;
                    string ReportName = "OperatorSkillsReport.rdlc";
                    string ReportFormate = viewModel.ExportType;
                    if (exportData != null)
                    {
                        _objMaster.generateReports(exportData, out rendered, out mini, ReportName, ReportFormate);

                        return File(rendered, mini);
                    }
                    break;
                   
            }
            viewModel.ExportTypes = _exportTypes.GetExportTypes();

            return View(viewModel);
        }
        [HttpGet]
        public ActionResult ModelManPowerReport()
        {

            OperatorSkillsViewModel model = new OperatorSkillsViewModel();
            //model.dtmodel = new DataTable();
            model.dtreport = new DataTable();

            model.Sections = _objOperator.GetSection();
            Session["Sections"] = model.Sections;
            model.Buildings = _objOperator.GetBuildings();

            Session["Building"] = model.Buildings;
            model.Lines = _objOperator.GetLines();
            Session["Line"] = model.Lines;
            model.ProjectModels = _objMaster.GetProjectModel();
            Session["ProjectModel"] = model.ProjectModels;
            model.dtdataTable = new DataTable();
           // return View(model);
          
            model.ExportTypes=_exportTypes.GetExportTypes();

            Session["Reports"] = model.dtreport;
            return View(model);

        }
        [HttpPost]
        public ActionResult ModelManPowerReport(OperatorSkillsViewModel viewModel,string Command)
        {
            string EmployeeId = Session["EmpNumber"].ToString();
            switch(Command)
            {

                case "Search":

                    viewModel.dtreport = _objMaster.GetModelManPower(viewModel.Buildings[0].BuildingId, viewModel.Lines[0].LineId, viewModel.ProjectModels[0].ProjectModelId);
                    Session["Reports"] = viewModel.dtreport;

                    break;
                case "Export":

                    DataTable exportData = (DataTable)Session["Reports"];

                    byte[] rendered;
                    string mini = string.Empty;
                    string ReportName = "ModelManPowerReport.rdlc";
                    string ReportFormate = viewModel.ExportType;
                    if (exportData != null)
                    {
                        _objMaster.generateReports(exportData, out rendered, out mini, ReportName, ReportFormate);

                        return File(rendered, mini);
                    }
                    break;
            }
           
           viewModel.Lines = (List<DOB.Line>)Session["Line"];
           viewModel.Buildings = (List<DOB.Building>)Session["Building"];
           viewModel.ProjectModels = (List<DOB.ProjectModel>)Session["ProjectModel"];
           viewModel.WorkStages = (List<DOB.WorkStage>)Session["WorkStage"];
           viewModel.SkillGroups = (List<DOB.SkillGroup>)Session["SkillGroup"];
            viewModel.Sections = (List<DOB.Section>)Session["Sections"];

            viewModel.ExportTypes = _exportTypes.GetExportTypes();
            return View(viewModel);
        }
        [HttpGet]
        public ActionResult LiveLineOperatorDetails()
        {

            OperatorSkillsViewModel model = new OperatorSkillsViewModel();
            model.LiveLine = new DataTable();


            return View(model);

        }

        [HttpPost]
        public ActionResult LiveLineOperatorDetails(OperatorSkillsViewModel viewModel, string Command)
        {
            //string EmployeeId = Session["EmpNumber"].ToString();
            switch (Command)
            {

                case "Search":

                    viewModel.LiveLine = _objMaster.LiveLineOperatorDetails();
                    Session["Reports"] = viewModel.LiveLine;

                    break;
                case "Export":

                    DataTable exportData = (DataTable)Session["Reports"];

                    byte[] rendered;
                    string mini = string.Empty;
                    string ReportName = "LiveLineOperatorDetails.rdlc";
                    string ReportFormate = viewModel.ExportType;
                    if (exportData != null)
                    {
                        _objMaster.generateReports(exportData, out rendered, out mini, ReportName, ReportFormate);

                        return File(rendered, mini);
                    }
                    break;
            }

            viewModel.ExportTypes = _exportTypes.GetExportTypes();
            return View(viewModel);
        }

        //[AcceptVerbs(HttpVerbs.Get | HttpVerbs.Post)]
        //public ActionResult OperatorSkillsReport2(EmployeeViewModel Model, string command)
        //{

        //    string EmployeeId = Session["EmpNumber"].ToString();
        //    try
        //    {
        //        switch (command)
        //        {
        //            case "Search":

        //                Model.dtReports = _objMaster.GetOperatorSkillsReport();
        //                Session["Report"] = Model.dtReports;
        //                break;
        //            case "Export":
        //                DataTable exportData = (DataTable)Session["Report"];
        //                break;
        //        }

        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //    return View(Model);
        //}
        [HttpGet]
        public ActionResult OperatorSkillsReport2()
        {
            var model = new EmployeeViewModel();
            model.dtReports= new DataTable();
            string EmployeeId = Session["EmpNumber"].ToString();
            return View(model);
        }

        [HttpPost]
        public ActionResult OperatorSkillsReport2(EmployeeViewModel model, string command)
        {
            string EmployeeId = Session["EmpNumber"].ToString();

            try
            {
                switch (command)
                {
                    case "Search":
                        model.dtReports = _objMaster.GetOperatorSkillsReport();
                        Session["Report"] = model.dtReports;
                        break;

                    case "Export":
                        DataTable exportData = (DataTable)Session["Report"];
                        // You might want to add logic here to handle the export functionality
                        break;
                }
            }
            catch (Exception)
            {
                throw;
            }

            return View(model);
        }





    }
}