using DBL;
using DOB;
using log4net;
using SkillMatrix.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Mvc;

namespace SkillMatrix.Controllers
{
    public class OperatorSkillsController : Controller
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(MasterController));
        OperatorSkillDBL _objOperator = new OperatorSkillDBL();
        MasterDBL _objMaster = new MasterDBL();

        // GET: OperatorSkills
        [HttpGet]
        public ActionResult EmployeeSearch()
        {
            OperatorSkillsViewModel model = new OperatorSkillsViewModel();

            model.dtemployee = new DataTable();
            model.dtskills = new DataTable();

            model.SkillGroups = new List<DOB.SkillGroup>();
            // Session["SkillGroup"] = model.SkillGroups;

            model.WorkStages = new List<DOB.WorkStage>(); //_objMaster.GetWorkStage();
                                                          // Session["WorkStage"] = model.WorkStages;

            model.ProjectModels = new List<DOB.ProjectModel>();

            // Session["ProjectModel"] = model.ProjectModels;

            model.Skills = new List<DOB.Skill>();
            model.Hours = new List<DOB.Hour>();
            model.dtoperatorskills = new DataTable();

            return View(model);
        }
        [HttpPost]
        public ActionResult SearchForEmployee(string EmployeeId)

        {
            OperatorSkillsViewModel model = new OperatorSkillsViewModel();

            try
            {
                int result = 0;


                model.dtemployee = _objOperator.GetOperatorSkillsEntryForm(EmployeeId,"Skill");
                if (model.dtemployee.Rows.Count<=0)
                {
                    model.dtemployee = _objOperator.GetOperatorSkillsEntryForm(EmployeeId, "");

                    if (model.dtemployee.Rows.Count > 0)
                    {
                        DOB.SkillEmployee objskill = new DOB.SkillEmployee();
                        //  objskill.Id = viewModel.Id;
                        objskill.EmployeeId = model.dtemployee.Rows[0]["EmployeeId"].ToString();
                        objskill.CreatedBy = Session["EmpNumber"].ToString();
                        objskill.DateofJoining = model.dtemployee.Rows[0]["DateofJoining"].ToString();
                        objskill.EmployeeName = model.dtemployee.Rows[0]["EmployeeName"].ToString();
                        objskill.Line = 1;// model.dtemployee.Rows[0]["Line"].ToString();
                        objskill.Building = 1;// model.dtemployee.Rows[0]["Building"].ToString();
                        objskill.Project = 1;// model.dtemployee.Rows[0]["Project"].ToString();
                        objskill.Model = 1;// model.dtemployee.Rows[0]["Model"].ToString();
                        objskill.Shift = 1;// model.dtemployee.Rows[0]["Shift"].ToString();
                        objskill.WeekOff = 1;//model.dtemployee.Rows[0]["WeekOff"].ToString();
                        objskill.FilePath = model.dtemployee.Rows[0]["FilePath"].ToString();

                        result = _objOperator.UpdateOperatorSkills(objskill);

                        if (result > 0)
                        {
                            model.dtemployee = _objOperator.GetOperatorSkillsEntryForm(EmployeeId, "Skill");
                        }
                    }
                    else
                    {
                        ModelState.AddModelError("Error", "Employee is not Exists In ETraining System!! Contact With Your Admin");
                        model.dtoperatorskills = new DataTable();
                    }
                }
               // int ProjectModelId = Convert.ToInt32(model.dtemployee.Rows[0]["Project"].ToString());

                if (model.dtemployee.Rows.Count>0)
                {
                    model.dtoperatorskills = _objOperator.GetOperatorSkills(EmployeeId, model.dtemployee.Rows[0]["ProjectName"].ToString());
                }
                else
                {
                    ModelState.AddModelError("Error","Employee is not Exists");
                    model.dtoperatorskills=new DataTable();
                }

               
            }

            catch (Exception ex)
            {
                ModelState.AddModelError("Error",ex.Message);
                model.dtoperatorskills = new DataTable();
            }
            model.SkillGroups = _objMaster.GetSkillGroup();
            Session["SkillGroup"] = model.SkillGroups;

            model.WorkStages = new List<DOB.WorkStage>(); //_objMaster.GetWorkStage();
            Session["WorkStage"] = model.WorkStages;

            model.ProjectModels = _objMaster.GetProjectModel();

            Session["ProjectModel"] = model.ProjectModels;
            
            model.Skills = _objMaster.GetSkills();
            Session["Skills"] = model.Skills;

            model.Hours = _objMaster.GetHour();
            Session["Hour"] = model.Hours;

            model.dtskills = new DataTable();


            return View("EmployeeSearch", model);
        }
       
        [HttpGet]
        public ActionResult OperatorSkillDetails()
        {
            
            return View();
        }
        [HttpPost]
        public ActionResult OperatorSkillDetails(OperatorSkillsViewModel model)
        {
            try
            {

                model.CreatedBy = Session["EmpNumber"].ToString();
                int result = _objOperator.InsertOperatorSkillDetails(model.EmployeeId, model.SkillGroups[0].SkillGroupId, model.WorkStages[0].WorkStageId, model.Trainer, model.Output, model.Fails, model.Failure, model.Skills[0].SkillId, model.DateOfTraining, model.Hours[0].HourId, model.CreatedBy, model.ProjectModels[0].ProjectModelId);
                if (result > 0)
                {
                    TempData["Mgs"] = "sucess";
                    TempData["Alert"] = "Sucessfully Created !!!";
                    //  return RedirectToAction("EmployeeSearch", model);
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
            model.dtskills = _objMaster.GetOperatorSkillDetails(model.EmployeeId, model.SkillGroups[0].SkillGroupId, model.WorkStages[0].WorkStageId);
            model.WorkStages = (List<DOB.WorkStage>)Session["WorkStage"];
            model.SkillGroups = (List<DOB.SkillGroup>)Session["SkillGroup"];
            model.ProjectModels = (List<DOB.ProjectModel>)Session["ProjectModel"];
            model.dtemployee = _objOperator.GetOperatorSkillsEntryForm(model.EmployeeId,"Skill");
            model.dtoperatorskills = _objOperator.GetOperatorSkills(model.EmployeeId, model.ProjectModels[0].ProjectModelName);

            return View("EmployeeSearch", model);
        }
        public ActionResult Edit(int Id)
        {

            DataTable dt = _objOperator.GetOperatorSkillsByGroupId(Id);
            EmployeeViewModel model = new EmployeeViewModel();

            model.Lines = _objOperator.GetLines();
            Session["Line"] = model.Lines;
            model.Buildings = _objOperator.GetBuildings();
            Session["Building"] = model.Buildings;
            model.Projects = _objOperator.GetProjects();
            Session["Project"] = model.Projects;
            model.Models = _objOperator.GetModels();
            Session["Model"] = model.Models;
            model.Shifts = _objOperator.GetShifts();
            Session["Shift"] = model.Shifts;
            model.WeekOffs = _objOperator.GetWeekOffs();
            Session["WeekOff"] = model.WeekOffs;
            model.EmployeeId = dt.Rows[0]["EmployeeId"].ToString();
            model.Id = Id;
            model.EmployeeName = dt.Rows[0]["EmployeeName"].ToString();
            model.Line = Convert.ToInt32(dt.Rows[0]["Line"]);
            model.Building = Convert.ToInt32(dt.Rows[0]["Building"]);
            model.Project = Convert.ToInt32(dt.Rows[0]["Project"]);
            model.Model = Convert.ToInt32(dt.Rows[0]["Model"]);
            model.Shift = Convert.ToInt32(dt.Rows[0]["Shift"]);
            model.WeekOff = Convert.ToInt32(dt.Rows[0]["Weekoff"]);
            model.DateofJoining = dt.Rows[0]["DateOfJoining"].ToString();

            return View(model);
        }
        [HttpPost]
        public ActionResult UpdateOperatorSkills(EmployeeViewModel viewModel)
        {
            DataTable dt = new DataTable();


            //if (!ModelState.IsValid)
            //    return View("Edit", model);

            DOB.SkillEmployee objskill = new DOB.SkillEmployee();
            objskill.Id = viewModel.Id;
            objskill.EmployeeId = viewModel.EmployeeId;
            objskill.CreatedBy = Session["EmpNumber"].ToString();
            objskill.DateofJoining = viewModel.DateofJoining;
            objskill.EmployeeName = viewModel.EmployeeName;
            objskill.Line = viewModel.Line;
            objskill.Building = viewModel.Building;
            objskill.Project = viewModel.Project;
            objskill.Model = viewModel.Model;
            objskill.Shift = viewModel.Shift;
            objskill.WeekOff = viewModel.WeekOff;


            int result = _objOperator.UpdateOperatorSkills(objskill);

            if (result > 0)
            {
                TempData["mgs"] = "Sucess";
                TempData["Alert"] = "Sucessfully Modified ";
                return RedirectToAction("EmployeeSearch", viewModel);
            }

            else
            {
                ModelState.AddModelError("ERROR", "Not Create OperatorSkills!!!!");
            }

            viewModel.Lines = (List<DOB.Line>)Session["Line"];
            viewModel.Buildings = (List<DOB.Building>)Session["Building"];
            viewModel.Projects = (List<DOB.Project>)Session["Project"];
            viewModel.Models = (List<DOB.Model>)Session["Model"];
            viewModel.Shifts = (List<DOB.Shift>)Session["Shift"];
            viewModel.WeekOffs = (List<DOB.WeekOff>)Session["WeekOff"];

            return View("Edit", viewModel);

        }
        public ActionResult Create()
        {
            EmployeeViewModel model = new EmployeeViewModel();

            model.Lines = _objOperator.GetLines();
            Session["Line"] = model.Lines;
            model.Buildings = _objOperator.GetBuildings();
            Session["Building"] = model.Buildings;
            model.Projects = _objOperator.GetProjects();
            Session["Project"] = model.Projects;
            model.Models = _objOperator.GetModels();
            Session["Model"] = model.Models;
            model.Shifts = _objOperator.GetShifts();
            Session["Shift"] = model.Shifts;
            model.WeekOffs = _objOperator.GetWeekOffs();
            Session["WeekOff"] = model.WeekOffs;
            return View(model);

        }
        [HttpPost]
        public ActionResult Create(EmployeeViewModel viewModel, HttpPostedFileBase file)
        {

            if (file != null)
            {
                MemoryStream target = new MemoryStream();
                file.InputStream.CopyTo(target);

                byte[] data = target.ToArray();
                String profilePic = Convert.ToBase64String(data);
                profilePic = "data:image/jpeg;base64," + profilePic;
                viewModel.ProfilePicture = profilePic;
            }

            DOB.SkillEmployee objskill = new DOB.SkillEmployee();
            objskill.Id = viewModel.Id;
            objskill.EmployeeId = viewModel.EmployeeId;
            objskill.CreatedBy = Session["EmpNumber"].ToString();
            objskill.DateofJoining = viewModel.DateofJoining;
            objskill.EmployeeName = viewModel.EmployeeName;
            objskill.Line = viewModel.Line;
            objskill.Building = viewModel.Building;
            objskill.Project = viewModel.Project;
            objskill.Model = viewModel.Model;
            objskill.Shift = viewModel.Shift;
            objskill.WeekOff = viewModel.WeekOff;
            objskill.FilePath = viewModel.ProfilePicture;

            int result = _objOperator.UpdateOperatorSkills(objskill);

            if (result > 0)
            {
                TempData["mgs"] = "Sucess";
                TempData["Alert"] = "Sucessfully Modified ";
                return RedirectToAction("EmployeeSearch", viewModel);
            }

            else
            {
                ModelState.AddModelError("ERROR", "Not Create OperatorSkills!!!!");
            }

            viewModel.Lines = (List<DOB.Line>)Session["Line"];
            viewModel.Buildings = (List<DOB.Building>)Session["Building"];
            viewModel.Projects = (List<DOB.Project>)Session["Project"];
            viewModel.Models = (List<DOB.Model>)Session["Model"];
            viewModel.Shifts = (List<DOB.Shift>)Session["Shift"];
            viewModel.WeekOffs = (List<DOB.WeekOff>)Session["WeekOff"];

           // return View("Edit", viewModel);
            return View(viewModel); 
        }
        [HttpGet]
        public ActionResult ModelManPower()
        {
            
            OperatorSkillsViewModel model = new OperatorSkillsViewModel();
            model.dtmodel = new DataTable();

            model.Sections = _objOperator.GetSection();
            Session["Sections"] = model.Sections;
            model.Buildings = _objOperator.GetBuildings();

            Session["Building"] = model.Buildings;
            model.Lines = _objOperator.GetLines();
            Session["Line"]=model.Lines;
            model.ProjectModels = _objMaster.GetProjectModel();
            Session["ProjectModel"]= model.ProjectModels;   
            model.dtdataTable = new DataTable();    
            return View(model);

        }

        [HttpPost]
        public ActionResult ModelManPower(OperatorSkillsViewModel model)
        {
           
            try
            
            {
                //int result = 0;
                model.CreatedBy = Session["EmpNumber"].ToString();

                model.dtmodel = _objMaster.GetSkillMappingData(model.ProjectModels[0].ProjectModelId);

                //if (result > 0)
                //{
                //    TempData["Mgs"] = "sucess";
                //    TempData["Alert"] = "Sucessfully Created !!!";
                  // return RedirectToAction("ModelManPower", model);
                //}
                //else
                //{
                //    ModelState.AddModelError("Error", "Already Exists !!!");
                //}

            }
            catch (Exception)
            {
                     
                throw;
            }
           
          //  model.dtdataTable = _objOperator.GetModelManPower(model.Buildings[0].BuildingId, model.Lines[0].LineId, model.ProjectModels[0].ProjectModelId);
            model.Lines = (List<DOB.Line>)Session["Line"];
            model.Buildings = (List<DOB.Building>)Session["Building"];
            model.ProjectModels = (List<DOB.ProjectModel>)Session["ProjectModel"];
            model.WorkStages = (List<DOB.WorkStage>)Session["WorkStage"];
            model.SkillGroups = (List<DOB.SkillGroup>)Session["SkillGroup"];
            model.Sections=(List<DOB.Section>)Session["Sections"];


            return View(model);
        }
        [HttpPost]
        public ActionResult SaveModelManPower(OperatorSkillsViewModel ViewModel)
         {
            try
            {
                int result = 0;

                ViewModel.CreatedBy = Session["EmpNumber"].ToString();
                foreach(ManPowerList ml in ViewModel.ManPowerLists)
                {
                     result = _objOperator.InsertModelManPower(ViewModel.BuildingId, ViewModel.LineId,ml.MappingId, ml.HeadCount, ml.Section, ml.SerialNumber, ml.ReaderId, ViewModel.CreatedBy);
                }
                if (result > 0)
                {
                    TempData["Mgs"] = "sucess";
                    TempData["Alert"] = "Sucessfully Created !!!";
                    return RedirectToAction("ModelManPower",ViewModel);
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
            //ViewModel.dtdataTable = _objOperator.GetModelManPower(ViewModel.Buildings[0].BuildingId, ViewModel.Lines[0].LineId, ViewModel.ProjectModels[0].ProjectModelId);
            //ViewModel.Lines = (List<DOB.Line>)Session["Line"];
            //ViewModel.Buildings = (List<DOB.Building>)Session["Building"];

            return View(ViewModel);
        }
    }

}