using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TG.MANAGER.Administration.Security;
using TG.MODEL.Administration.Security;

namespace TG.MICROBIZ.WEB.Controllers
{
    public class AccountController : Controller
    {
        #region Interface declearation
        private readonly IUserinformationMANAGER _iuserinformationmanager;
        #endregion
        public AccountController():this(new UserinformationMANAGER())
        {
            
        } 
        
        public AccountController(IUserinformationMANAGER iuserinformationmanager)
        {
            this._iuserinformationmanager = iuserinformationmanager;
        }
        // GET: Account
        public ActionResult SignIn()
        {
            return View();
        }
        [HttpPost]
        public ActionResult SignIn(UserinformationMODEL usermodel)
        {
            try
            {
                
                System.Web.HttpContext.Current.Session["Userid"] = "";
                System.Web.HttpContext.Current.Session["SystemId"] = "";
                System.Web.HttpContext.Current.Session["Userfullname"] = "";

                UserinformationMODEL _usermodel = _iuserinformationmanager.Getlogininformation(usermodel.Username, usermodel.Password);                
                if (_usermodel != null)
                {                    
                    System.Web.HttpContext.Current.Session["SystemId"] = _usermodel.SystemId;
                    System.Web.HttpContext.Current.Session["Userfullname"] = _usermodel.Employename;
                    return RedirectToAction("Dashboard","Adminpanel");
                }

                else
                {
                    return RedirectToAction("SignIn", "Account");
                }
                
            }
            catch (Exception ex)
            {
                return RedirectToAction("SignIn", "Account");
                throw ex;
            }
        }

        public ActionResult SignOut()
        {
            try
            {                
                Session.Remove("Userid");
                Session.Remove("Userfullname");
                return RedirectToAction("SignIn", "Account");
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}