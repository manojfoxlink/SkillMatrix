using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using DBL;
using log4net;
using SkillMatrix.Models;

namespace SkillMatrix.Controllers
{
    public class AccountController : Controller
    {
        private static readonly ILog Log = log4net.LogManager.GetLogger(typeof(AccountController));

        Employee _objBalEmployee = new Employee();

        // GET: Account
        public ActionResult Login(string returnUrl)
      
        {
            try
            {
                EnsureLoggedOut();
                LoginViewModel objLogin = new LoginViewModel();
                Random objRandom = new Random();


                objLogin.hdrandomSeed = FormsAuthentication.HashPasswordForStoringInConfigFile(Convert.ToString(objRandom.Next()), "MD5");

                objLogin.ReturnUrl = returnUrl;

                return View(objLogin);
            }
            catch (Exception)
            {


            }

            return View();
        }
        [HttpPost]
        public ActionResult Login(LoginViewModel login)
        {
            try
            {
                if (!ModelState.IsValid)
                   
                   return View(login);

               DataSet ds = ReturnEmployeeDetails(login.UserId);

                if (ds.Tables.Count > 0)
                {
                    DataTable dt1 = ds.Tables["Employees"];
                    DataTable dt2 = ds.Tables["Roles"];
                    Session["MenusList"] = ds.Tables["Menus"];
                    string storedpassword = (dt1.AsEnumerable().Where(p => p.Field<string>("EmpNumber") == login.UserId.ToUpper()).Select(p => p.Field<string>("Password"))).FirstOrDefault();

                    if (ReturnHash(storedpassword, login.hdrandomSeed) == login.Password)
                    {
                        int UserId = (dt1.AsEnumerable().Where(p => p.Field<string>("EmpNumber") == login.UserId.ToUpper()).Select(p => p.Field<Int32>("EmpId"))).FirstOrDefault();

                        string Name = (dt1.AsEnumerable().Where(p => p.Field<string>("EmpNumber") == login.UserId.ToUpper()).Select(p => p.Field<string>("Name"))).FirstOrDefault();
                        string Picture = (dt1.AsEnumerable().Where(p => p.Field<string>("EmpNumber") == login.UserId.ToUpper()).Select(p => p.Field<string>("ProfilePicture"))).FirstOrDefault();

                        if (Picture != null & Picture != "")
                        {
                            Session["Picture"] = Picture;

                        }
                        else
                        {
                            Session["Picture"] = "";
                        }
                        Session["Name"] = Name;
                        Session["EmpNumber"] = login.UserId;
                        int RoleId = (dt2.AsEnumerable().Where(p => p.Field<string>("RoleName") == "Admin").Select(p => p.Field<int>("RoleId"))).FirstOrDefault();

                        if (RoleId != 0)
                        {
                            Session["IsAdmin"] = true;
                        }
                        else
                        {
                            Session["IsAdmin"] = false;
                        }

                        SignInRemember(login.UserId, login.IsRememberMe);
                        string strGuid = Convert.ToString(Guid.NewGuid());

                        Session["UserID"] = UserId;

                        Session["AuthenticationToken"] = strGuid;

                        Response.Cookies.Add(new HttpCookie("AuthenticationToken", strGuid));
                        return RedirectToLocal(login.ReturnUrl);
                         
                    }
                    else
                    {
                        ModelState.AddModelError("ERROR", "The user name or password provided is incorrect.");

                    }
                }
                else
                {

                    ModelState.AddModelError("ERROR", "Access Denied! Invalid User");
                }

            }
            catch (Exception ex)
            {

                Log.Error("Hi I am log4net Error Level", ex);
                Log.Fatal("Hi I am log4net Fatal Level", ex);
            }

            return View(login);
        }

        [HttpGet]
        private void EnsureLoggedOut()
        {

            if (Session["UserID"] != null)
                Logout();
        }
        [HttpPost]
        public ActionResult Logout()
        {

            try
            {
                Session.Abandon();
                Session.Clear();
                Session.RemoveAll();
                FormsAuthentication.SignOut();
                if (Request.Cookies["ASP.NET_SessionId"] != null)
                {
                    Response.Cookies["ASP.NET_SessionId"].Value = string.Empty;
                    Response.Cookies["ASP.NET_SessionId"].Expires = DateTime.Now.AddMonths(-10);
                }
                if (Request.Cookies["AuthenticationToken"] != null)
                {
                    Response.Cookies["AuthenticationToken"].Value = string.Empty;
                    Response.Cookies["AuthenticationToken"].Expires = DateTime.Now.AddMonths(-10);
                }
                return RedirectToAction("Login", "Account");
            }
            catch (Exception ex)
            {

                Log.Error("Hi I am log4net Error Level", ex);
                Log.Fatal("Hi I am log4net Fatal Level", ex);

            }
            return View();
        }


        private void SignInRemember(string userName, bool isPersistent = false)
        {

            FormsAuthentication.SignOut();


            FormsAuthentication.SetAuthCookie(userName, isPersistent);
        }
        private ActionResult RedirectToLocal(string returnUrl)
        {
            try
            {

                if (Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }
                else
                {
                    return RedirectToAction("Index", "Home");
                }
            }

            catch (Exception ex)
            {
                Log.Error("Hi I am log4net Error Level", ex);
                Log.Fatal("Hi I am log4net Fatal Level", ex);
                throw;
            }
        }


        #region --> Campare
        // ReturnHash
        [NonAction]
        public string ReturnHash(string strPassword, string token)
        {

            string strHash = null;
            string RandomNo = token;
#pragma warning disable 618
            return strHash = FormsAuthentication.HashPasswordForStoringInConfigFile((RandomNo + strPassword.ToUpper()), "MD5");
#pragma warning restore 618
        }
        #endregion
        public DataSet ReturnEmployeeDetails(string userName)
        {

            DataSet dsEmpDetails = new DataSet();
            dsEmpDetails = _objBalEmployee.GetEmployeeDetails(userName);

            return dsEmpDetails;
        }


    }
}