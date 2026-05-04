using DBL;
using DOB;
using log4net;
using SkillMatrix.Filter;
using SkillMatrix.Models;
using SkillMatrix.Utils;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Linq;
using System.Runtime.Remoting;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using static System.Collections.Specialized.BitVector32;

namespace SkillMatrix.Controllers
{
    public class MasterController : Controller
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(MasterController));
        MasterDBL _objMaster = new MasterDBL();
        Converters Converter= new Converters();
        OperatorSkillDBL _objOperator = new OperatorSkillDBL();
        // GET: Master
        public ActionResult Index()
        {
            MasterViewModel model = new MasterViewModel();
            model.SkillGroups = _objMaster.GetSkillGroup();
            Session["SkillGroup"] = model.SkillGroups;


            model.WorkStages = new List<DOB.WorkStage>(); //_objMaster.GetWorkStage();
            Session["WorkStage"] = model.WorkStages;

            model.priorities = _objMaster.GetPriority();

            Session["Priority"] = model.priorities;

            model.ProjectModels = _objMaster.GetProjectModel();
            Session["ProjectModel"]=model.ProjectModels;    


            return View(model);
        }
        [HttpGet]
        public ActionResult SkillGroup()
        {
            
            return View();
        }
        [HttpPost]
        public ActionResult SkillGroup(MasterViewModel model,string Command)
        {
            DOB.SkillGroup skillGroup = new DOB.SkillGroup();
            


            try
            {
                int result = 0;
                skillGroup.CreatedBy= Session["EmpNumber"].ToString();

                skillGroup.SkillGroupId = model.SkillGroupId;
                skillGroup.SkillGroupName = model.SkillGroupName;
                        //if (ModelState.IsValid)
                        //return View();

                        result = _objMaster.InsertSkillGroup(skillGroup, Command);
                
                
                if (result > 0)
                {
                    TempData["Mgs"] = "Sucess";
                    TempData["Alert"] = "Sucessfully  Created!!!";
                    //  return RedirectToAction("Index");
                    return RedirectToAction("Index", model);
                }
                else
                {
                    ModelState.AddModelError("Error", "Already Exists  !!!");

                }
            }
            catch (Exception)
            {

                throw;
            }
            model.SkillGroups = (List<DOB.SkillGroup>)Session["SkillGroup"];
            model.WorkStages = new List<DOB.WorkStage>();
            model.priorities = new List<DOB.Priority>();
            model.ProjectModels = new List<DOB.ProjectModel>();
            Session["SkillGroup"] = model.SkillGroups;
            return View("Index", model);
            
        }
        [HttpGet]
        public ActionResult WorkStage()
        {
            
           
            return View();

        }
        [HttpPost]
        public ActionResult WorkStage(MasterViewModel model,string Command)
        {
            DOB.WorkStage WorkStage = new DOB.WorkStage();

            try
            {
                int result = 0;
                WorkStage.CreatedBy = Session["EmpNumber"].ToString();
                WorkStage.WorkStageId = model.WorkStageId;
                WorkStage.SkillGroupId = model.SkillGroupId;
                WorkStage.WorkStageName = model.WorkStageName;
                WorkStage.PriotityId = model.PriorityId;

                //if (ModelState.IsValid)
                //return View();

                 result = _objMaster.InsertWorkStage(WorkStage,Command);
                if (result > 0)
                {
                    TempData["Mgs"] = "Sucess";
                    TempData["Alert"] = "Sucessfully  Created!!!";
                     return RedirectToAction("Index");
                    //return View("index", model);
                }
                else
                {
                    ModelState.AddModelError("Error", "Already Exists  !!!");

                }
            }
            catch (Exception)
            {

                throw;
            }
            model.WorkStages = (List<DOB.WorkStage>)Session["WorkStage"];
            model.SkillGroups = (List<DOB.SkillGroup>)Session["SkillGroup"];
            model.ProjectModels = (List<DOB.ProjectModel>)Session["ProjectModel"];
            model.priorities = (List<DOB.Priority>)Session["Priority"];



            return View("Index", model);
            

        }
        [HttpGet]
        public ActionResult ProjectModel()
        {
            return View();
        }
        [HttpPost]
        public ActionResult ProjectModel(MasterViewModel model,string Command)
        {
            DOB.ProjectModel ProjectModel = new DOB.ProjectModel();

            try
            {
                int result = 0;
                model.CreatedBy = Session["EmpNumber"].ToString();

                

                ProjectModel.ProjectModelId = model.ProjectModelId;
                ProjectModel.ProjectModelName =model.ProjectModelName;

                result = _objMaster.InsertProjectModel(ProjectModel, Command);
                if(result > 0)
                {
                    TempData["Mgs"] = "sucess";
                    TempData["Alert"] = "Sucessfully Created !!!";
                    return RedirectToAction("Index", model);
                }
                else
                {
                    ModelState.AddModelError("Error", "Already Exists !!!");
                }
            }
            catch (Exception)
            {

                throw;
            }
            model.WorkStages = (List<DOB.WorkStage>)Session["WorkStage"];
            model.SkillGroups = (List<DOB.SkillGroup>)Session["SkillGroup"];
            model.ProjectModels = (List<DOB.ProjectModel>)Session["ProjectModel"];
            model.priorities = (List<DOB.Priority>)Session["Priority"];

            return View("Index", model);
        }

        [HttpGet]
        public ActionResult Mapping()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Mapping(MasterViewModel model)
        {

            try
            {

                
                model.CreatedBy = Session["EmpNumber"].ToString();

                int result=_objMaster.InsertMapping(model.SkillGroupId,model.WorkStageId,model.ProjectModelId,model.CreatedBy);

                if (result > 0)
                {
                    TempData["Mgs"] = "sucess";
                    TempData["Alert"] = "Sucessfully Created !!!";
                    return RedirectToAction("Index", model);
                }
                else
                {
                    ModelState.AddModelError("Error", "Already Exists !!!");
                }

            }
            catch (Exception)
            {

                throw;
            }

            model.WorkStages = (List<DOB.WorkStage>)Session["WorkStage"];
            model.SkillGroups = (List<DOB.SkillGroup>)Session["SkillGroup"];
            model.ProjectModels = (List<DOB.ProjectModel>)Session["ProjectModel"];
            model.priorities = (List<DOB.Priority>)Session["Priority"];
            return View("Index",model);
        }
        [HttpPost]
        public ActionResult SkillsByGroupId(int SkillGroupId)
        {
            string PlantCode = string.Empty;
            List<DOB.WorkStage> Skilllist = new List<DOB.WorkStage>();

            DataTable Skilldt = _objMaster.GetSkillsByGroupId(SkillGroupId);

            string retStr = string.Empty;
            Skilllist = Skilldt.DataTableToList<DOB.WorkStage>();

            Session["WorkStages"] = Skilllist;

            retStr = Converter.ConvertToJson(Skilldt);


            return Json(retStr, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult BulkUpload()
        {
            return View();
        }
        [HttpPost]
        public ActionResult BulkUpload(HttpPostedFileBase file, string Command)
        {
            string filepath = string.Empty;


            string EmpNumber = (string)Session["EmpNumber"];
            if (file != null)
            {
                string path = Server.MapPath("~/Upload_Files/");
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                filepath = path + "Temp";
                string extension = Path.GetExtension(file.FileName);
                file.SaveAs(filepath);

                string conString = string.Empty;
                if (extension != ".xls")
                {
                    switch (extension)
                    {
                        case ".xls": //Excel 97-03.
                            conString = ConfigurationManager.ConnectionStrings["Excel03ConString"].ConnectionString;
                            break;
                        case ".xlsx": //Excel 07 and above.
                            conString = ConfigurationManager.ConnectionStrings["Excel07ConString"].ConnectionString;
                            break;
                    }

                    conString = string.Format(conString, filepath);

                    using (OleDbConnection connExcel = new OleDbConnection(conString))
                    {
                        using (OleDbCommand cmdExcel = new OleDbCommand())
                        {
                            using (OleDbDataAdapter odaExcel = new OleDbDataAdapter())
                            {
                                DataTable dt = new DataTable();
                                cmdExcel.Connection = connExcel;

                                //Get the name of First Sheet.
                                connExcel.Open();
                                DataTable dtExcelSchema;
                                dtExcelSchema = connExcel.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                                string sheetName = dtExcelSchema.Rows[0]["TABLE_NAME"].ToString();
                                connExcel.Close();

                                //Read Data from First Sheet.
                                connExcel.Open();
                                cmdExcel.CommandText = "SELECT * From [" + sheetName + "] WHERE [EmployeeId] IS NOT NULL";
                                odaExcel.SelectCommand = cmdExcel;
                                odaExcel.Fill(dt);
                                connExcel.Close();


                                //int j = 1;
                                int j = _objMaster.InsertOperatorBulkUpload(dt, EmpNumber);
                                if (j > 0)
                                {
                                    TempData["mgs"] = "Sucess";
                                    TempData["Alert"] = "Sucessfully User Created!!!";

                                    return RedirectToAction("BulkUpload");
                                }
                                else
                                {
                                    ModelState.AddModelError("ERROR", "Employee Raw Details already Inserted");
                                }


                            }
                        }
                    }
                }
                else
                {
                    ModelState.AddModelError("ERROR", "Dont use lower vesion you can use excel 2007 above vesion");
                }
            }
            MasterViewModel objMaster = new MasterViewModel();
           

            return View(objMaster);
        }
        [HttpGet]
        public ActionResult MultiSkillBulkUpload()
        {
            return View();
        }
        [HttpPost]
        public ActionResult MultiSkillBulkUpload(HttpPostedFileBase file, string Command)
        {
            string filepath = string.Empty;


            string EmpNumber = (string)Session["EmpNumber"];
            if (file != null)
            {
                string path = Server.MapPath("~/Upload_Files/");
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                filepath = path + "Temp";
                string extension = Path.GetExtension(file.FileName);
                file.SaveAs(filepath);

                string conString = string.Empty;
                if (extension != ".xls")
                {
                    switch (extension)
                    {
                        case ".xls": //Excel 97-03.
                            conString = ConfigurationManager.ConnectionStrings["Excel03ConString"].ConnectionString;
                            break;
                        case ".xlsx": //Excel 07 and above.
                            conString = ConfigurationManager.ConnectionStrings["Excel07ConString"].ConnectionString;
                            break;
                    }

                    conString = string.Format(conString, filepath);

                    using (OleDbConnection connExcel = new OleDbConnection(conString))
                    {
                        using (OleDbCommand cmdExcel = new OleDbCommand())
                        {
                            using (OleDbDataAdapter odaExcel = new OleDbDataAdapter())
                            {
                                DataTable dt = new DataTable();
                                cmdExcel.Connection = connExcel;

                                //Get the name of First Sheet.
                                connExcel.Open();
                                DataTable dtExcelSchema;
                                dtExcelSchema = connExcel.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                                string sheetName = dtExcelSchema.Rows[0]["TABLE_NAME"].ToString();
                                connExcel.Close();

                                //Read Data from First Sheet.
                                connExcel.Open();
                                cmdExcel.CommandText = "SELECT * From [" + sheetName + "] WHERE [EmployeeId] IS NOT NULL";
                                odaExcel.SelectCommand = cmdExcel;
                                odaExcel.Fill(dt);
                                connExcel.Close();


                                //int j = 1;
                                int j = _objMaster.InsertMultiSkillBulkUpload(dt, EmpNumber);
                                if (j > 0)
                                {
                                    TempData["mgs"] = "Sucess";
                                    TempData["Alert"] = "Sucessfully User Created!!!";
                                    TempData["SuccessMessage"] = "Bulk upload successfull!";

                                    return RedirectToAction("BulkUpload");
                                }
                                else
                                {
                                    ModelState.AddModelError("ERROR", "Employee Multi Skills already Inserted");
                                    TempData["ErrorMessage"] = "Bulk upload failed. Employees' multi-skills might already exist.";
                                }


                            }
                        }
                    }
                }
                else
                {
                    ModelState.AddModelError("ERROR", "Dont use lower vesion you can use excel 2007 above vesion");
                }
            }
            MasterViewModel objMaster = new MasterViewModel();


            return View(objMaster);
        }

        [HttpGet]
        public ActionResult MultiSkill()
        {
            MultiSkillModelView model = new MultiSkillModelView();
            

            model.ProjectModels = _objMaster.GetProjectModel();
            Session["ProjectModel"] = model.ProjectModels;

            model.SkillGroups = _objMaster.GetSkillGroup();
            Session["SkillGroup"] = model.SkillGroups;


            model.WorkStages = new List<DOB.WorkStage>(); //_objMaster.GetWorkStage();
            //Session["WorkStage"] = model.WorkStages;

            return View(model);
        }

        [HttpPost]
        public ActionResult MultiSkill(MultiSkillModelView model1)
        {
            try
            {
                

                model1.ProjectModels = (List<DOB.ProjectModel>)Session["ProjectModel"];
                model1.SkillGroups = (List<DOB.SkillGroup>)Session["SkillGroup"];
                model1.WorkStages = (List<DOB.WorkStage>)Session["WorkStage"];

                if (!ModelState.IsValid)
                    return View(model1);

                MultiSkill obj = new MultiSkill();

                

                
                obj.EmpNumber = model1.EmpNumber;
                obj.DateofJoining = model1.DateofJoining;
                obj.SkillGroupId = model1.SkillGroupId;
                obj.WorkStageId = model1.WorkStageId;
                obj.ProjectModelId = model1.ProjectModelId;
                obj.CycleTime = model1.CycleTime;
                obj.SopProcess= model1.SopProcess;
                obj.WorkQuality = model1.WorkQuality;
                obj.StarValue = model1.StarValue;
                obj.PrimaryStage = model1.PrimaryStage;
                obj.ScoreEvualation = model1.ScoreEvualation;
                obj.CreatedBy = Session["EmpNumber"].ToString();
                
                int i = _objMaster.InsertMultiSkill(obj);

                if (i > 0)
                {
                    TempData["mgs"] = "Sucess";
                    TempData["Alert"] = "Sucessfully Multi Skill Details Created!!!";
                    return RedirectToAction("MultiSkill");
                }
                else
                {
                    ModelState.AddModelError("ERROR", "Already Exists This MultiSkill Details !!!");
                }

            }
            catch (Exception ex)
            {

                //throw;
                ModelState.AddModelError("ERROR", ex.Message);
            }

            return View(model1);


        }

        #region --> Post Method For StageByModule

        [HttpPost]
        public ActionResult GetWorkStagebySkillGroup(int SkillGroupId)
        {
            string PlantCode = string.Empty;

            List<DOB.WorkStage> PeriodList = new List<DOB.WorkStage>();

            DataTable dt = _objMaster.GetWorkStagebySkillGroup(SkillGroupId);

            PeriodList = dt.DataTableToList<DOB.WorkStage>();

            string retStr = string.Empty;

            Session["WorkStage"] = PeriodList;

            retStr = Converter.ConvertToJson(dt);

            return Json(retStr, JsonRequestBehavior.AllowGet);
        }

        #endregion

    }
}